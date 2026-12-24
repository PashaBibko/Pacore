using System;
using System.Reflection;
using UnityEngine;

namespace Pacore
{
    [Serializable]
    public struct MonoBehaviourScript
    {
        [SerializeField]
        internal string Typename;

#if UNITY_EDITOR
        [SerializeField]
        internal UnityEditor.MonoScript Script;
#endif // UNITY_EDITOR

        private Type mCachedType;

        public Type Type => mCachedType ?? UpdateType();

        private Type UpdateType()
        {
#if UNITY_EDITOR
            // Stores most recent name of the mono script type (if still in the editor)
            if (Script == null)
                Typename = Script.GetClass().FullName;
#endif // UNITY_EDITOR

            if (string.IsNullOrEmpty(Typename))
                return null;
            
            // Searches all loaded assemblies for the type
            foreach (Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type t = asm.GetType(Typename);
                if (t != null)
                {
                    mCachedType = t;
                    break;
                }
            }
            
            // Logs an error if it was unable to find the type
            if (mCachedType == null)
                Debug.LogError($"MonoBehaviourScript was unable to find [{Typename}]");

            return mCachedType;
        }
    }
}
