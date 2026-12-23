using System.Runtime.CompilerServices;
using UnityEngine;

namespace Pacore.PashaBibko
{
    public struct SmoothedValue
    {
        private readonly float mSmoothTime;
        private float mVelocity;

        public float Value { get; private set; }
        public float Target { get; set; }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public SmoothedValue(float smoothTime, float initial = 0.0f, float? target = null)
        {
            Target = target ?? initial;
            mSmoothTime = smoothTime;
            Value = initial;

            mVelocity = 0.0f;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public float Update(float? dt = null)
        {
            return Value = Mathf.SmoothDamp
            (
                current: Value,
                target: Target,
                currentVelocity: ref mVelocity,
                smoothTime: mSmoothTime,
                maxSpeed: Mathf.Infinity,
                deltaTime: dt ?? Time.deltaTime
            );
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator float(SmoothedValue v) => v.Value;
    }
    
    public struct SmoothedVector2
    {
        private readonly float mSmoothTime;
        private Vector2 mVelocity;
        
        public Vector2 Value { get; private set; }
        public Vector2 Target { get; set; }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public SmoothedVector2(float smoothTime, Vector2? initial = null, Vector2? target = null)
        {
            Target = target ?? initial ?? Vector2.zero;
            Value = initial ?? Vector2.zero;
            mSmoothTime = smoothTime;
            
            mVelocity = Vector2.zero;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector2 Update(float? dt = null)
        {
            return Value = Vector2.SmoothDamp
            (
                current: Value,
                target: Target,
                currentVelocity: ref mVelocity,
                smoothTime: mSmoothTime,
                maxSpeed: Mathf.Infinity,
                deltaTime: dt ?? Time.deltaTime
            );
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator Vector2(SmoothedVector2 v) => v.Value;
    }

    public struct SmoothedVector3
    {
        private readonly float mSmoothTime;
        private Vector3 mVelocity;
        
        public Vector3 Value { get; private set; }
        public Vector3 Target { get; set; }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public SmoothedVector3(float smoothTime, Vector3? initial = null, Vector3? target = null)
        {
            Target = target ?? initial ?? Vector3.zero;
            Value = initial ?? Vector3.zero;
            mSmoothTime = smoothTime;
            
            mVelocity = Vector3.zero;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Vector3 Update(float? dt = null)
        {
            return Value = Vector3.SmoothDamp
            (
                current: Value,
                target: Target,
                currentVelocity: ref mVelocity,
                smoothTime: mSmoothTime,
                maxSpeed: Mathf.Infinity,
                deltaTime: dt ?? Time.deltaTime
            );
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static implicit operator Vector3(SmoothedVector3 v) => v.Value;
    }
}
