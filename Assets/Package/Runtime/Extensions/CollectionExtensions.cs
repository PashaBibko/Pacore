using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Random = UnityEngine.Random;

namespace Pacore.Extensions
{
    public static class CollectionExtensions
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNullOrEmpty<T>(this T[] array)
            => array == null || array.Length == 0;
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNullOrEmpty<T>(this List<T> list)
            => list == null || list.Count == 0;
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNullOrEmpty<T>(this HashSet<T> hashSet)
            => hashSet == null || hashSet.Count == 0;
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNullOrEmpty<TKey, TValue>(this Dictionary<TKey, TValue> dict)
            => dict == null || dict.Count == 0;
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T GetRandom<T>(this T[] array, System.Random rng = null)
        {
            int index = rng?.Next(0, array.Length) ?? Random.Range(0, array.Length);
            return array[index];
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static int AddRange<T>(this HashSet<T> set, IEnumerable<T> items)
            => items.Count(set.Add);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T GetRandom<T>(this List<T> list, System.Random rng = null)
        {
            int index = rng?.Next(0, list.Count) ?? Random.Range(0, list.Count);
            return list[index];
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void RemoveAtSwapBack<T>(this List<T> list, int index)
        {
            if ((uint)index >= (uint)list.Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            int last = list.Count - 1;
            list[index] = list[last];
            list.RemoveAt(last);
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool RemoveSwapBack<T>(this List<T> list, T item)
        {
            int index = list.IndexOf(item);
            if (index < 0)
                return false;

            list.RemoveAtSwapBack(index);
            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T GetWrapped<T>(this List<T> list, int index)
        {
            if (list.Count == 0)
                throw new InvalidOperationException("List is empty.");
            
            int i = index % list.Count;
            return list[i < 0 ? i + list.Count : i];
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static TValue GetOrAdd<TKey, TValue>(this Dictionary<TKey, TValue> dict, TKey key, Func<TValue> factory)
        {
            if (!dict.TryGetValue(key, out TValue value))
            {
                value = factory();
                dict.Add(key, value);
            }

            return value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AddToList<TKey, TValue>(this Dictionary<TKey, List<TValue>> dict, TKey key, TValue value)
            => dict.GetOrAdd(key, () => new List<TValue>()).Add(value);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void AddRangeToList<TKey, TValue>(this Dictionary<TKey, List<TValue>> dict, TKey key, IEnumerable<TValue> values)
            => dict.GetOrAdd(key, () => new List<TValue>()).AddRange(values);
    }
}
