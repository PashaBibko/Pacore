using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Pacore.StateMachine
{
    public interface IPredicate
    {
        protected internal void OnStateEntered() { }
        protected internal bool Evaluate();
    }

    public class FuncPredicate : IPredicate
    {
        private readonly Func<bool> mFunc;

        public FuncPredicate(Func<bool> func)
        {
            mFunc = func;
        }

        bool IPredicate.Evaluate() => mFunc.Invoke();
    }

    // Stays true from Trigger() until the owning state is next entered. Evaluating it does not
    // consume the trigger, so it is safe to combine with other predicates
    public class TriggeredPredicate : IPredicate
    {
        private bool mTriggered;

        bool IPredicate.Evaluate() => mTriggered;

        void IPredicate.OnStateEntered() => mTriggered = false;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Trigger() => mTriggered = true;

        // Read only way to see if it has been triggered
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsTriggered() => mTriggered;
    }

    // True when every inner predicate is true. Does NOT short-circuit: every inner predicate is
    // evaluated each time so stateful ones (timers) never miss a frame
    public class AndPredicate : IPredicate
    {
        private readonly IPredicate[] mPredicates;

        public AndPredicate(params IPredicate[] predicates)
        {
            mPredicates = predicates;
        }

        bool IPredicate.Evaluate()
        {
            bool result = true;
            foreach (IPredicate predicate in mPredicates)
                result &= predicate.Evaluate();

            return result;
        }

        void IPredicate.OnStateEntered()
        {
            foreach (IPredicate predicate in mPredicates)
                predicate.OnStateEntered();
        }
    }

    // True when any inner predicate is true. Does NOT short-circuit: every inner predicate is
    // evaluated each time so stateful ones never miss a frame
    public class OrPredicate : IPredicate
    {
        private readonly IPredicate[] mPredicates;

        public OrPredicate(params IPredicate[] predicates)
        {
            mPredicates = predicates;
        }

        bool IPredicate.Evaluate()
        {
            bool result = false;
            foreach (IPredicate predicate in mPredicates)
                result |= predicate.Evaluate();

            return result;
        }

        void IPredicate.OnStateEntered()
        {
            foreach (IPredicate predicate in mPredicates)
                predicate.OnStateEntered();
        }
    }

    public class NotPredicate : IPredicate
    {
        private readonly IPredicate mInner;

        public NotPredicate(IPredicate inner)
        {
            mInner = inner;
        }

        bool IPredicate.Evaluate() => !mInner.Evaluate();

        void IPredicate.OnStateEntered() => mInner.OnStateEntered();
    }

    // True once the given amount of seconds has passed since the state was entered
    public class TimeElapsedPredicate : IPredicate
    {
        private readonly float mDuration;
        private readonly bool mUnscaled;
        private float mStartTime;

        public TimeElapsedPredicate(float seconds, bool unscaledTime = false)
        {
            mDuration = seconds;
            mUnscaled = unscaledTime;
        }

        private float Now
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => mUnscaled ? Time.unscaledTime : Time.time;
        }

        bool IPredicate.Evaluate() => Now - mStartTime >= mDuration;

        void IPredicate.OnStateEntered() => mStartTime = Now;

        // Restarts the timer from now, for use outside of state entry
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Restart() => mStartTime = Now;

        public float Elapsed => Now - mStartTime;
    }

    // True once the inner predicate has been true for the given amount of seconds in a row
    // Predicates are evaluated every frame unless the state changes, but if a frame is ever missed
    // (e.g. a global transition skipped because another one changed the state) it cannot know what
    // happened in that gap, so the streak is treated as broken
    public class DelayedPredicate : IPredicate
    {
        private readonly IPredicate mInner;
        private readonly float mDelay;
        private readonly bool mUnscaled;

        private float mTrueSince;
        private int mLastTrueFrame = -1;

        public DelayedPredicate(IPredicate inner, float seconds, bool unscaledTime = false)
        {
            mInner = inner;
            mDelay = seconds;
            mUnscaled = unscaledTime;
        }

        bool IPredicate.Evaluate()
        {
            if (!mInner.Evaluate())
            {
                mLastTrueFrame = -1;
                return false;
            }

            float now = mUnscaled ? Time.unscaledTime : Time.time;
            int frame = Time.frameCount;

            // Starts a new streak if this is the first true frame or a frame was missed
            if (mLastTrueFrame != frame && mLastTrueFrame != frame - 1)
                mTrueSince = now;

            mLastTrueFrame = frame;
            return now - mTrueSince >= mDelay;
        }

        void IPredicate.OnStateEntered()
        {
            mLastTrueFrame = -1;
            mInner.OnStateEntered();
        }
    }

    // True once Trigger() has been called the given amount of times since the owning state was
    // entered. Evaluating it does not consume the count, which only resets on state entry
    public class CountedTriggerPredicate : IPredicate
    {
        private readonly int mRequired;

        public CountedTriggerPredicate(int count)
        {
            mRequired = Mathf.Max(1, count);
        }

        bool IPredicate.Evaluate() => Count >= mRequired;

        void IPredicate.OnStateEntered() => Count = 0;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Trigger() => Count++;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ResetCount() => Count = 0;

        public int Count { get; private set; }
    }
}
