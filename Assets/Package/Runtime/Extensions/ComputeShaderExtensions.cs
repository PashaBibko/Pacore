using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Pacore.PashaBibko
{
    public static class ComputeShaderExtensions
    {
        private static readonly Dictionary<string, int> sPropertyIdCache = new();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int GetPropertyId(string name)
            => sPropertyIdCache.GetOrAdd(name, () => Shader.PropertyToID(name));

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetCachedTexture(this ComputeShader cs, int kernel, string name, Texture texture)
            => cs.SetTexture(kernel, GetPropertyId(name), texture);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetCachedBuffer(this ComputeShader cs, int kernel, string name, ComputeBuffer buffer)
            => cs.SetBuffer(kernel, GetPropertyId(name), buffer);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetCachedInt(this ComputeShader cs, string name, int value)
            => cs.SetInt(GetPropertyId(name), value);
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetCachedIntArray(this ComputeShader cs, string name, int[] values)
            => cs.SetInts(GetPropertyId(name), values);
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetCachedFloat(this ComputeShader cs, string name, float value)
            => cs.SetFloat(GetPropertyId(name), value);
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetCachedFloatArray(this ComputeShader cs, string name, float[] values)
            => cs.SetFloats(GetPropertyId(name), values);
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetCachedVector(this ComputeShader cs, string name, Vector4 value)
            => cs.SetVector(GetPropertyId(name), value);
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetCachedBool(this ComputeShader cs, string name, bool value)
            => cs.SetBool(GetPropertyId(name), value);
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetCachedMatrix(this ComputeShader cs, string name, Matrix4x4 value)
            => cs.SetMatrix(GetPropertyId(name), value);
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetCachedMatrixArray(this ComputeShader cs, string name, Matrix4x4[] values)
            => cs.SetMatrixArray(GetPropertyId(name), values);
    }
}
