using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Pacore.PashaBibko.StateMachine
{
    public abstract class BaseState<TData> where TData : struct
    {
        private sealed class CoroutineEntry
        {
            public Coroutine mHandle;
            public Action mCleanup;
        }

        private readonly HashSet<CoroutineEntry> mRunningCoroutines = new();
        internal MonoBehaviour mOwner;

        protected void RunCoroutine(IEnumerator routine, Action cleanup = null)
        {
            CoroutineEntry entry = new() { mCleanup = cleanup };
            mRunningCoroutines.Add(entry);

            entry.mHandle = mOwner.StartCoroutine(Wrap(entry, routine));
        }

        private IEnumerator Wrap(CoroutineEntry entry, IEnumerator routine)
        {
            while (true)
            {
                object current;
                try
                {
                    if (!routine.MoveNext()) break;
                    current = routine.Current;
                }

                catch (Exception e)
                {
                    Debug.LogException(e);
                    break;
                }

                yield return current; // Nested yields pass through
            }

            // Only runs on natural completion (or exception). Stop paths handle their own cleanup
            if (mRunningCoroutines.Remove(entry))
                entry.mCleanup?.Invoke();
        }

        internal void StopAllCoroutines()
        {
            List<CoroutineEntry> snapshot = new(mRunningCoroutines);
            mRunningCoroutines.Clear(); // Stops double fire cleanups

            foreach (CoroutineEntry e in snapshot)
            {
                if (e.mHandle != null) mOwner.StopCoroutine(e.mHandle);
                e.mCleanup?.Invoke();
            }
        }

        protected internal virtual void OnAttach(ref TData data) { }

        protected internal virtual void OnEnterState(ref TData data) { }
        protected internal virtual void OnExitState(ref TData data) { }

        protected internal virtual void OnFixedUpdate(ref TData data) { }
        protected internal virtual void OnLateUpdate(ref TData data) { }
        protected internal virtual void OnUpdate(ref TData data) { }

        // ReSharper disable once InconsistentNaming
        // Disabled to keep parity with how it is declared in normal MonoBehaviours
        protected internal Transform transform { get; internal set; }

        internal Type mType;
    }
}
