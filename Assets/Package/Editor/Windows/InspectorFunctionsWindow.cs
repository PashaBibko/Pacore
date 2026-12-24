using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Pacore.Editor.Windows
{
    public class InspectorFunctionsWindow : EditorWindow, IHasCustomMenu
    {
        private readonly Dictionary<Component, bool> mExpanded = new();

        // Values the user has entered for each method's parameters, kept between repaints.
        // Also saved to InspectorFunctionArgumentStore so they survive domain reloads
        private readonly Dictionary<(Component, MethodInfo), object[]> mArguments = new();

        private Vector2 mScroll;

        [MenuItem("Pacore/Open Inspector Functions Window")]
        [MenuItem("Window/General/Inspector Functions Window")]
        public static void OpenWindow() => GetWindow<InspectorFunctionsWindow>();

        private void OnEnable()
        {
            titleContent = new GUIContent
            (
                "Inspector Exposed Functions",
                EditorGUIUtility.IconContent("UnityEditor.InspectorWindow").image
            );
        }

        public void AddItemsToMenu(GenericMenu menu)
        {
            menu.AddItem(new GUIContent("Clear Saved Arguments"), false, () =>
            {
                InspectorFunctionArgumentStore.instance.Clear();
                mArguments.Clear();
                Repaint();
            });
        }

        private void OnSelectionChange()
        {
            mExpanded.Clear();

            // Keep entered arguments for components that still exist, drop destroyed ones
            foreach ((Component, MethodInfo) key in mArguments.Keys.Where(k => k.Item1 == null).ToList())
                mArguments.Remove(key);

            Repaint();
        }

        private void OnHierarchyChange() => Repaint();
        private void OnInspectorUpdate() => Repaint();

        private void OnGUI()
        {
            GameObject selected = Selection.activeGameObject;
            if (selected == null)
            {
                EditorGUILayout.Space();
                EditorGUILayout.HelpBox("Select a GameObject.", MessageType.Info);
                return;
            }

            mScroll = EditorGUILayout.BeginScrollView(mScroll);

            foreach (Component component in selected.GetComponents<Component>())
            {
                // Missing scripts come back as null
                if (component == null) continue;

                // Returns null if it has external methods built in with Pacore (Unity components)
                MethodInfo[] methods = GetMethods(component);
                bool hasMethods = methods == null || methods.Length > 0;

                bool isOpen = mExpanded.GetValueOrDefault(component, hasMethods);
                isOpen = EditorGUILayout.InspectorTitlebar(isOpen, component);
                mExpanded[component] = isOpen;

                if (isOpen)
                {
                    EditorGUI.indentLevel++;

                    if (DrawComponent(component, methods))
                        EditorUtility.SetDirty(component);

                    EditorGUI.indentLevel--;
                }
            }

            EditorGUILayout.EndScrollView();
        }

        private static MethodInfo[] GetMethods(Component component)
        {
            return component switch
            {
                Transform => null,

                var _ => component.GetType()
                    .GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                    .Where(m => m.IsDefined(typeof(InspectorCallableAttribute)))
                    .ToArray()
            };
        }

        private bool DrawComponent(Component component, MethodInfo[] methods)
        {
            // Unity component methods have to be stored differently as we can't attach them to the class
            if (methods == null)
                return DrawUnityComponent(component);

            if (methods.Length == 0)
            {
                EditorGUILayout.HelpBox("No Inspector Functions found.", MessageType.Info);
                return false;
            }

            bool pressed = false;
            foreach (MethodInfo method in methods)
            {
                InspectorCallableAttribute attr = method.GetCustomAttribute<InspectorCallableAttribute>();
                if (method.GetParameters().Length == 0)
                {
                    if (GUILayout.Button(attr.InspectorMethodName))
                    {
                        object result = method.Invoke(component, null);
                        if (attr.LogResult)
                            Debug.Log(result);
                        
                        pressed = true;
                    }
                }

                else
                {
                    pressed |= DrawMethodWithParameters(component, method, attr);
                }
            }

            return pressed;
        }

        private bool DrawMethodWithParameters(Component component, MethodInfo method, InspectorCallableAttribute attr)
        {
            ParameterInfo[] parameters = method.GetParameters();
            object[] arguments = GetArguments(component, method, parameters);
            bool pressed = false;

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            ParameterInfo[] unsupported = parameters.Where(p => !IsSupported(p.ParameterType)).ToArray();
            if (unsupported.Length > 0)
            {
                string list = string.Join(", ", unsupported.Select(p => $"{p.Name} ({p.ParameterType.Name})"));
                EditorGUILayout.HelpBox($"{attr.InspectorMethodName}: unsupported parameter types: {list}", MessageType.Warning);
            }
            else
            {
                if (GUILayout.Button(attr.InspectorMethodName))
                {
                    object result = method.Invoke(component, arguments);
                    if (attr.LogResult)
                        Debug.Log($"{attr.InspectorMethodName} returned: [{result}]");
                    
                    pressed = true;
                }
                
                EditorGUI.BeginChangeCheck();

                for (int i = 0; i < parameters.Length; i++)
                {
                    GUIContent label = new(ObjectNames.NicifyVariableName(parameters[i].Name));
                    arguments[i] = DrawParameterField(label, parameters[i].ParameterType, arguments[i]);
                }

                if (EditorGUI.EndChangeCheck())
                {
                    string key = InspectorFunctionArgumentStore.GetKey(component, method);
                    if (key != null)
                        InspectorFunctionArgumentStore.instance.Store(key, parameters, arguments);
                }
            }

            EditorGUILayout.EndVertical();
            return pressed;
        }

        private object[] GetArguments(Component component, MethodInfo method, ParameterInfo[] parameters)
        {
            if (mArguments.TryGetValue((component, method), out object[] arguments))
                return arguments;

            arguments = parameters.Select(GetDefaultValue).ToArray();

            // Restore values saved before the last domain reload or editor restart, if any
            string key = InspectorFunctionArgumentStore.GetKey(component, method);
            if (key != null)
                InspectorFunctionArgumentStore.instance.TryLoad(key, parameters, arguments);

            mArguments[(component, method)] = arguments;
            return arguments;
        }

        private static object GetDefaultValue(ParameterInfo parameter)
        {
            Type type = parameter.ParameterType;

            // Respect C# default parameter values, e.g. void Foo(int count = 5)
            if (parameter.HasDefaultValue && parameter.DefaultValue != null)
                return type.IsEnum ? Enum.ToObject(type, parameter.DefaultValue) : parameter.DefaultValue;

            return type.IsValueType ? Activator.CreateInstance(type) : null;
        }

        private static bool IsSupported(Type type)
            => type == typeof(int)
               || type == typeof(float)
               || type == typeof(bool)
               || type == typeof(Vector2)
               || type == typeof(Vector3)
               || type.IsEnum
               || typeof(Object).IsAssignableFrom(type);

        private static object DrawParameterField(GUIContent label, Type type, object value)
        {
            if (type == typeof(int))
                return EditorGUILayout.IntField(label, (int)value);

            if (type == typeof(float))
                return EditorGUILayout.FloatField(label, (float)value);

            if (type == typeof(bool))
                return EditorGUILayout.Toggle(label, (bool)value);

            if (type == typeof(Vector2))
                return EditorGUILayout.Vector2Field(label, (Vector2)value);

            if (type == typeof(Vector3))
                return EditorGUILayout.Vector3Field(label, (Vector3)value);

            if (type.IsEnum)
            {
                return type.IsDefined(typeof(FlagsAttribute))
                    ? EditorGUILayout.EnumFlagsField(label, (Enum)value)
                    : EditorGUILayout.EnumPopup(label, (Enum)value);
            }

            if (typeof(Object).IsAssignableFrom(type))
                return EditorGUILayout.ObjectField(label, (Object)value, type, true);

            return value;
        }

        private static bool DrawUnityComponent(Component component)
        {
            bool pressed = false;
            switch (component)
            {
                case Transform transform:
                {
                    if (GUILayout.Button("Reset to origin"))
                    {
                        transform.position = Vector3.zero;
                        pressed = true;
                    }

                    break;
                }

                default:
                    Debug.LogError($"No Inspector Functions found for {component.GetType().Name}");
                    break;
            }

            return pressed;
        }
    }
}
