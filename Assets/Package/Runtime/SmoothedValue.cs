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

        [InspectorName("Velocity"), HideInInspector, SerializeField]
        private float InternalVelocity;

        public float? Target { get; set; }

        public float Value
        {
            get => InternalValue;
            set
            {
                InternalVelocity = 0f;
                InternalValue = value;
            }
        }

        public float Velocity => InternalVelocity;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public SmoothedValue(float smoothTime, float initial = 0.0f, float? target = null)
        {
            InternalValue = initial;
            SmoothTime = smoothTime;
            Target = target;

            InternalVelocity = 0.0f;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public float Update(float? dt = null)
        {
            return Value = Mathf.SmoothDamp
            (
                current: Value,
                target: Target ?? Value,
                currentVelocity: ref InternalVelocity,
                smoothTime: SmoothTime,
                maxSpeed: Mathf.Infinity,
                deltaTime: dt ?? Time.deltaTime
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator float(SmoothedValue v) => v.Value;
    }

    [System.Serializable]
    public struct SmoothedVector2 : IAlwaysExpandInspector
    {
        [InspectorName("Value"), SerializeField]
        private Vector2 InternalValue;

        [InspectorName("Smooth Time"), SerializeField]
        public float SmoothTime;

        [InspectorName("Velocity"), HideInInspector, SerializeField]
        private Vector2 InternalVelocity;

        public Vector2? Target { get; set; }

        public Vector2 Value
        {
            get => InternalValue;
            set
            {
                InternalVelocity = Vector2.zero;
                InternalValue = value;
            }
        }

        public Vector2 Velocity => InternalVelocity;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public SmoothedVector2(float smoothTime, Vector2? initial = null, Vector2? target = null)
        {
            InternalValue = initial ?? Vector2.zero;
            SmoothTime = smoothTime;
            Target = target;

            InternalVelocity = Vector2.zero;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2 Update(float? dt = null)
        {
            return Value = Vector2.SmoothDamp
            (
                current: Value,
                target: Target ?? Value,
                currentVelocity: ref InternalVelocity,
                smoothTime: SmoothTime,
                maxSpeed: Mathf.Infinity,
                deltaTime: dt ?? Time.deltaTime
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator Vector2(SmoothedVector2 v) => v.Value;
    }

    [System.Serializable]
    public struct SmoothedVector3 : IAlwaysExpandInspector
    {
        [InspectorName("Value"), SerializeField]
        private Vector3 InternalValue;

        [InspectorName("Smooth Time"), SerializeField]
        public float SmoothTime;

        [InspectorName("Velocity"), HideInInspector, SerializeField]
        private Vector3 InternalVelocity;

        public Vector3? Target { get; set; }

        public Vector3 Value
        {
            get => InternalValue;
            set
            {
                InternalVelocity = Vector3.zero;
                InternalValue = value;
            }
        }

        public Vector3 Velocity => InternalVelocity;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public SmoothedVector3(float smoothTime, Vector3? initial = null, Vector3? target = null)
        {
            InternalValue = initial ?? Vector3.zero;
            SmoothTime = smoothTime;
            Target = target;

            InternalVelocity = Vector3.zero;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3 Update(float? dt = null)
        {
            return Value = Vector3.SmoothDamp
            (
                current: Value,
                target: Target ?? Value,
                currentVelocity: ref InternalVelocity,
                smoothTime: SmoothTime,
                maxSpeed: Mathf.Infinity,
                deltaTime: dt ?? Time.deltaTime
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator Vector3(SmoothedVector3 v) => v.Value;
    }
}
