using UnityEngine;

namespace Pacore.Extensions
{
    public static class VectorExtensions
    {
        public static Vector2 With(this Vector2 v, float? x = null, float? y = null)
            => new(x ?? v.x, y ?? v.y);
        
        public static Vector3 With(this Vector3 v, float? x = null, float? y = null, float? z = null)
            => new(x ?? v.x, y ?? v.y, z ?? v.z);
        
        public static Vector4 With(this Vector4 v, float? x = null, float? y = null, float? z = null, float? w = null)
            => new(x ?? v.x, y ?? v.y, z ?? v.z, w ?? v.w);
        
        public static Vector3 Flat(this Vector3 v)
            => new(v.x, 0f, v.z);

        public static void Flatten(this Vector3 v)
            => v.y = 0f;
        
        public static Vector3 ToXZ(this Vector2 v)
            => new(v.x, 0f, v.y);
        
        public static Vector2 FromXZ(this Vector3 v)
            => new(v.x, v.z);

        public static Vector2 DirectionTo(this Vector2 from, Vector2 to)
            => (to - from).normalized;
        
        public static Vector3 DirectionTo(this Vector3 from, Vector3 to)
            => (to - from).normalized;
        
        public static bool InRangeOf(this Vector2 a, Vector2 b, float range)
            => (a - b).sqrMagnitude <= range * range;
        
        public static bool InRangeOf(this Vector3 a, Vector3 b, float range)
            => (a - b).sqrMagnitude <= range * range;
    }
}
