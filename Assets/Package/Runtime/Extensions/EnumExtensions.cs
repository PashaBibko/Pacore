using System;
using System.Linq;

namespace Pacore.Extensions
{
    public static class EnumCache<T> where T : struct, Enum
    {
        // Distinct, because two names sharing a value would make Next() get stuck
        private static readonly T[] sValues = ((T[])Enum.GetValues(typeof(T))).Distinct().ToArray();

        public static ReadOnlySpan<T> Values => sValues;
        public static int Count => sValues.Length;
        
        public static int IndexOf(T value) => Array.IndexOf(sValues, value);
    }

    public static class EnumExtensions
    {
        public static T Next<T>(this T value) where T : struct, Enum
        {
            int i = EnumCache<T>.IndexOf(value);
            return EnumCache<T>.Values[(i + 1) % EnumCache<T>.Count];
        }

        public static T Previous<T>(this T value) where T : struct, Enum
        {
            int i = EnumCache<T>.IndexOf(value);
            return EnumCache<T>.Values[i <= 0 ? EnumCache<T>.Count - 1 : i - 1];
        }
    }
}
