using UnityEditor;
using UnityEngine;

namespace Pacore.Editor.Drawers
{
    [CustomPropertyDrawer(typeof(NumericRange))]
    public class NumericRangeDrawer : PropertyDrawer
    {
        private static readonly GUIContent sMinGUIContent = new("Min");
        private static readonly GUIContent sMaxGUIContent = new("Max");
        
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            label = EditorGUI.BeginProperty(position, label, property);

            // Draws the main label and returns the space left for the fields
            Rect content = EditorGUI.PrefixLabel(position, label);

            // Stop nested indentation from shifting the fields
            int oldIndent = EditorGUI.indentLevel;
            float oldLabelWidth = EditorGUIUtility.labelWidth;
            EditorGUI.indentLevel = 0;

            const float GAP = 10f;
            float width = (content.width - GAP) / 2f;
            Rect minRect = new(content.x, content.y, width, content.height);
            Rect maxRect = new(content.x + width + GAP, content.y, width, content.height);

            EditorGUIUtility.labelWidth = 28f; // width of "Min" / "Max"
            EditorGUI.BeginChangeCheck();
            
            SerializedProperty minProp = property.FindPropertyRelative("MinValue");
            float originalMin = minProp.floatValue;
            
            SerializedProperty maxProp = property.FindPropertyRelative("MaxValue");
            float originalMax = maxProp.floatValue;
            
            EditorGUI.PropertyField(minRect, minProp, sMinGUIContent);
            EditorGUI.PropertyField(maxRect, maxProp, sMaxGUIContent);
            
            bool changed = EditorGUI.EndChangeCheck();
            if (changed)
            {
                if (minProp.floatValue > maxProp.floatValue)
                {
                    minProp.floatValue = originalMin;
                    maxProp.floatValue = originalMax;
                    
                    Debug.LogWarning($"User tried to set invalid values for NumericRange");
                }
            }

            EditorGUIUtility.labelWidth = oldLabelWidth;
            EditorGUI.indentLevel = oldIndent;

            EditorGUI.EndProperty();
        }
    }
}
