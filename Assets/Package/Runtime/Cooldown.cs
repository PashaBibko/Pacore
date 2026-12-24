using UnityEngine;

namespace Pacore
{
    [System.Serializable]
    public struct Cooldown : IAlwaysExpandInspector
    {
        [SerializeField]
        private float Duration;
        
        private float mRemainingDuration;
        
        public Cooldown(float duration, bool startAtZero = true)
        {
            mRemainingDuration = startAtZero ? 0f : duration;
            Duration = duration;
        }

        public void Update(float? deltaTime = null)
        {
            float dt = deltaTime ?? Time.deltaTime;
            mRemainingDuration = Mathf.Max(0f, mRemainingDuration - dt);
        }

        public bool TryUse(float? deltaTime = null, float? duration = null)
        {
            Update(deltaTime);
            if (mRemainingDuration != 0f)
                return false;

            mRemainingDuration = duration ?? Duration;
            return true;
        }

        public void Reset() => mRemainingDuration = 0f;
    }
}
