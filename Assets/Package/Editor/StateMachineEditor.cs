using Pacore.StateMachine;
using UnityEditor;

namespace Pacore.Editor.StateMachine
{
    [CustomEditor(typeof(StateMachineBehaviour<>), editorForChildClasses: true)]
    public class StateMachineEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(serializedObject.FindProperty("m_Script"));
            
            SerializedProperty property = serializedObject.FindProperty("SharedData");
            if (property != null) DrawChildren(property);
            
            serializedObject.ApplyModifiedProperties();
        }

        private static void DrawChildren(SerializedProperty prop)
        {
            SerializedProperty it = prop.Copy();
            SerializedProperty end = prop.GetEndProperty();

            bool enterChildren = true;
            while (it.NextVisible(enterChildren) && !SerializedProperty.EqualContents(it, end))
            {
                EditorGUILayout.PropertyField(it, true);
                enterChildren = false;
            }
        }
    }
}