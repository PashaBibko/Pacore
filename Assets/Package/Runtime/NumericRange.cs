using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Pacore
{
    [Serializable]
    public struct NumericRange
    {
        [SerializeField] private float MinValue;
        [SerializeField] private float MaxValue;

        public float Min
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => MinValue;
        
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set
            {
                if (value > MaxValue)
                {
                    Debug.LogError("Cannot assign a min value smaller than the max value.");
                    return;
                }

                MinValue = value;
            }
        }

        public float Max
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => MaxValue;
            
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set
            {
                if (value < MinValue)
                {
                    Debug.LogError("Cannot assign a max value smaller than the min value.");
                    return;
                }

                MaxValue = value;
            }
        }

        public float Range => Max - Min;
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public NumericRange(float min = 0f, float max = 1f)
        {
            MinValue = min;
            MaxValue = max;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public float GetRandomValue()
            => Random.Range(MinValue, MaxValue);
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(float value)
            => value >= Min && value <= Max;
    }
}
