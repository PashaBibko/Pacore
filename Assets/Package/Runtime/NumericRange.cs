using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Pacore
{
    [Serializable]
    public struct NumericRange
    {
        [SerializeField, InspectorName("Min")] private float MinValue;
        [SerializeField, InspectorName("Max")] private float MaxValue;

        public float Min
        {
            get => MinValue;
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
            get => MaxValue;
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
        public float GetRandomValue() => Random.Range(MinValue, MaxValue);

        public NumericRange(float min = 0f, float max = 1f)
        {
            MinValue = min;
            MaxValue = max;
        }
    }
}
