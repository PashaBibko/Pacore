using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Pacore.Extensions
{
    public static class GameObjectExtensions
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T AddComponent<T>(this Component c, MonoBehaviourScript script)
            where T : MonoBehaviour
        {
            if (script.Type != null)
                return c.gameObject.AddComponent(script.Type) as T;
            
            return null;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T AddComponent<T>(this GameObject go, MonoBehaviourScript script)
            where T : MonoBehaviour
        {
            if (script.Type != null)
                return go.AddComponent(script.Type) as T;

            return null;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryGetComponent<T>(this Component c, MonoBehaviourScript script, out T component)
            where T : MonoBehaviour
        {
            if (script.Type != null)
                component = c.gameObject.GetComponent(script.Type) as T;
            else
                component = null;

            return component != null;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool TryGetComponent<T>(this GameObject go, MonoBehaviourScript script, out T component)
            where T : MonoBehaviour
        {
            if (script.Type != null)
                component = go.GetComponent(script.Type) as T;
            else
                component = null;
            
            return component != null;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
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

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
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

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetPosition(this Transform t, float? x = null, float? y = null, float? z = null)
            => t.position = t.position.With(x, y, z);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetPosition(this GameObject go, float? x = null, float? y = null, float? z = null)
            => go.transform.SetPosition(x, y, z);
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetLocalPosition(this Transform t, float? x = null, float? y = null, float? z = null)
            => t.localPosition = t.localPosition.With(x, y, z);
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetLocalPosition(this GameObject go, float? x = null, float? y = null, float? z = null)
            => go.transform.SetLocalPosition(y, x, z);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetEuler(this Transform t, float? x = null, float? y = null, float? z = null)
            => t.eulerAngles = t.eulerAngles.With(x, y, z);


        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetEuler(this GameObject go, float? x = null, float? y = null, float? z = null)
            => go.transform.SetEuler(x, y, z);
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetLocalEuler(this Transform t, float? x = null, float? y = null, float? z = null)
            => t.localEulerAngles = t.localEulerAngles.With(x, y, z);
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetLocalEuler(this GameObject go, float? x = null, float? y = null, float? z = null)
            => go.transform.SetLocalEuler(x, y, z);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetScale(this Transform t, float? x = null, float? y = null, float? z = null)
            => t.localScale = t.localScale.With(x, y, z);
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetScale(this GameObject go, float? x = null, float? y = null, float? z = null)
            => go.transform.SetScale(x, y, z);
    }
}
