using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Pacore.Editor.Windows
{
    public class InspectorFunctionsWindow : EditorWindow
    {
        private readonly Dictionary<Component, bool> mExpanded = new();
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
        
        private void OnSelectionChange()
        {
            mExpanded.Clear();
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

        private static bool DrawComponent(Component component, MethodInfo[] methods)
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
                if (GUILayout.Button(method.GetCustomAttribute<InspectorCallableAttribute>().InspectorMethodName))
                {
                    method.Invoke(component, null);
                    pressed = true;
                }
            }

            return pressed;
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
