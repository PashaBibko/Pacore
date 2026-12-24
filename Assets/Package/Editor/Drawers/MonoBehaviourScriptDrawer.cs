using UnityEditor;
using UnityEngine;

namespace Pacore.Editor.Drawers
{
    [CustomPropertyDrawer(typeof(MonoBehaviourScript))]
    public class MonoBehaviourScriptDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SerializedProperty script = property.FindPropertyRelative("Script");
            MonoScript chosen = EditorGUI.ObjectField
            (
                position,
                label,
                script.objectReferenceValue,
                typeof(MonoScript),
                false
            ) as MonoScript;

            if (script.objectReferenceValue != chosen)
            {
                script.objectReferenceValue = chosen;
                
                SerializedProperty typenameProperty = property.FindPropertyRelative("Typename");
                typenameProperty.stringValue = chosen?.GetClass().FullName;
            }
        }
    }
}