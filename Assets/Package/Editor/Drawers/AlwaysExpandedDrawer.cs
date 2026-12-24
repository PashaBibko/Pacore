using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Pacore.Editor.Drawers
{
    [CustomPropertyDrawer(typeof(AlwaysExpandedInspectorAttribute))]
    [CustomPropertyDrawer(typeof(IAlwaysExpandInspector), useForChildren: true)]
    public class AlwaysExpandedDrawer : PropertyDrawer
    {
        private static float Spacing => EditorGUIUtility.standardVerticalSpacing;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            // Floats, strings, Vector3s etc. have nothing to expand
            if (property.propertyType != SerializedPropertyType.Generic)
            {
                EditorGUI.PropertyField(position, property, label, true);
                return;
            }

            label = EditorGUI.BeginProperty(position, label, property);

            Rect row = new(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
            EditorGUI.LabelField(row, label, EditorStyles.boldLabel);
            row.y += row.height + Spacing;

            EditorGUI.indentLevel++;
            foreach (SerializedProperty child in GetChildren(property))
            {
                row.height = EditorGUI.GetPropertyHeight(child, true);
                EditorGUI.PropertyField(row, child, true);
                row.y += row.height + Spacing;
            }

            EditorGUI.indentLevel--;

            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.Generic)
                return EditorGUI.GetPropertyHeight(property, label, true);

            float height = EditorGUIUtility.singleLineHeight;
            foreach (SerializedProperty child in GetChildren(property))
                height += Spacing + EditorGUI.GetPropertyHeight(child, true);
            return height;
        }

        // Direct visible children only; PropertyField draws anything deeper
        private static IEnumerable<SerializedProperty> GetChildren(SerializedProperty property)
        {
            SerializedProperty child = property.Copy();
            SerializedProperty end = property.GetEndProperty();
            bool enterChildren = true;

            while (child.NextVisible(enterChildren) && !SerializedProperty.EqualContents(child, end))
            {
                enterChildren = false;
                yield return child;
            }
        }
    }
}
