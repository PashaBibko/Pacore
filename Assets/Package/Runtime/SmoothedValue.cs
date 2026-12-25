using System.Runtime.CompilerServices;
using UnityEngine;

namespace Pacore
{
    [System.Serializable]
    public struct SmoothedValue : IAlwaysExpandInspector
    {
        [InspectorName("Value"), SerializeField]
        private float InternalValue;

        [InspectorName("Smooth Time"), SerializeField]
        public float SmoothTime;

        private float mInternalVelocity;

        public float? Target { get; set; }

        public float Value
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => InternalValue;
            
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set
            {
                mInternalVelocity = 0f;
                InternalValue = value;
            }
        }

        public float Velocity => mInternalVelocity;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public SmoothedValue(float smoothTime, float initial = 0.0f, float? target = null)
        {
            InternalValue = initial;
            SmoothTime = smoothTime;
            Target = target;

            mInternalVelocity = 0.0f;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public float Update(float? dt = null)
        {
            return InternalValue = Mathf.SmoothDamp
            (
                current: InternalValue,
                target: Target ?? InternalValue,
                currentVelocity: ref mInternalVelocity,
                smoothTime: SmoothTime,
                maxSpeed: Mathf.Infinity,
                deltaTime: dt ?? Time.deltaTime
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator float(SmoothedValue v) => v.InternalValue;
    }

    [System.Serializable]
    public struct SmoothedVector2 : IAlwaysExpandInspector
    {
        [InspectorName("Value"), SerializeField]
        private Vector2 InternalValue;

        [InspectorName("Smooth Time"), SerializeField]
        public float SmoothTime;

        private Vector2 mInternalVelocity;

        public Vector2? Target { get; set; }

        public Vector2 Value
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => InternalValue;
            
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set
            {
                mInternalVelocity = Vector2.zero;
                InternalValue = value;
            }
        }

        public Vector2 Velocity => mInternalVelocity;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public SmoothedVector2(float smoothTime, Vector2? initial = null, Vector2? target = null)
        {
            InternalValue = initial ?? Vector2.zero;
            SmoothTime = smoothTime;
            Target = target;

            mInternalVelocity = Vector2.zero;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2 Update(float? dt = null)
        {
            return InternalValue = Vector2.SmoothDamp
            (
                current: InternalValue,
                target: Target ?? InternalValue,
                currentVelocity: ref mInternalVelocity,
                smoothTime: SmoothTime,
                maxSpeed: Mathf.Infinity,
                deltaTime: dt ?? Time.deltaTime
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator Vector2(SmoothedVector2 v) => v.InternalValue;
    }

    [System.Serializable]
    public struct SmoothedVector3 : IAlwaysExpandInspector
    {
        [InspectorName("Value"), SerializeField]
        private Vector3 InternalValue;

        [InspectorName("Smooth Time"), SerializeField]
        public float SmoothTime;

        private Vector3 mInternalVelocity;

        public Vector3? Target { get; set; }

        public Vector3 Value
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => InternalValue;
            
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set
            {
                mInternalVelocity = Vector3.zero;
                InternalValue = value;
            }
        }

        public Vector3 Velocity => mInternalVelocity;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public SmoothedVector3(float smoothTime, Vector3? initial = null, Vector3? target = null)
        {
            InternalValue = initial ?? Vector3.zero;
            SmoothTime = smoothTime;
            Target = target;

            mInternalVelocity = Vector3.zero;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3 Update(float? dt = null)
        {
            return InternalValue = Vector3.SmoothDamp
            (
                current: InternalValue,
                target: Target ?? InternalValue,
                currentVelocity: ref mInternalVelocity,
                smoothTime: SmoothTime,
                maxSpeed: Mathf.Infinity,
                deltaTime: dt ?? Time.deltaTime
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator Vector3(SmoothedVector3 v) => v.InternalValue;
    }
}
