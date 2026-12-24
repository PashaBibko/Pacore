using UnityEditor;
using UnityEngine;

namespace Pacore.Editor.Drawers
{
    [CustomPropertyDrawer(typeof(RequiredFieldAttribute))]
    public class RequiredFieldDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            bool missing = property.propertyType == SerializedPropertyType.ObjectReference
                           && !property.hasMultipleDifferentValues
                           && property.objectReferenceValue == null;

            if (missing)
            {
                EditorGUI.DrawRect(position, new Color(1f, 0.2f, 0.2f, 0.3f));
                label.tooltip = "This reference is required.";
            }

            EditorGUI.PropertyField(position, property, label, true);
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
            => EditorGUI.GetPropertyHeight(property, label, true);
    }
}
