using System.Linq;
using UnityEngine;

namespace Pacore.Extensions
{
    public static class GameObjectExtensions
    {
        public static T AddComponent<T>(this Component c, MonoBehaviourScript script)
            where T : MonoBehaviour
        {
            if (script.Type != null)
                return c.gameObject.AddComponent(script.Type) as T;
            
            return null;
        }

        public static T AddComponent<T>(this GameObject go, MonoBehaviourScript script)
            where T : MonoBehaviour
        {
            if (script.Type != null)
                return go.AddComponent(script.Type) as T;

            return null;
        }

        public static bool TryGetComponent<T>(this Component c, MonoBehaviourScript script, out T component)
            where T : MonoBehaviour
        {
            if (script.Type != null)
                component = c.gameObject.GetComponent(script.Type) as T;
            else
                component = null;

            return component != null;
        }

        public static bool TryGetComponent<T>(this GameObject go, MonoBehaviourScript script, out T component)
            where T : MonoBehaviour
        {
            if (script.Type != null)
                component = go.GetComponent(script.Type) as T;
            else
                component = null;
            
            return component != null;
        }

        public static void DestroyAllChildren(this Component c)
        {
#if UNITY_EDITOR
            foreach (Transform child in c.transform.Cast<Transform>().ToList())
            {
                if (UnityEditor.EditorApplication.isPlaying)
                    Object.Destroy(child.gameObject);
                else
                    Object.DestroyImmediate(child.gameObject);
            }
#else
            foreach (Transform child in c.transform)
                Object.Destroy(child.gameObject);
#endif // UNITY_EDITOR
        }

        public static void DestroyAllChildren(this GameObject go)
        {
#if UNITY_EDITOR
            foreach (Transform child in go.transform.Cast<Transform>().ToList())
            {
                if (UnityEditor.EditorApplication.isPlaying)
                    Object.Destroy(child.gameObject);
                else
                    Object.DestroyImmediate(child.gameObject);
            }
#else
            foreach (Transform child in go.transform)
                Object.Destroy(child.gameObject);
#endif // UNITY_EDITOR
        }
    }
}
