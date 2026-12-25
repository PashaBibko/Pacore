using UnityEngine;

namespace Pacore
{
    public class LazyComponent<T> where T : Component
    {
        private T mCachedComponent;

        public T Get(Component component, bool addIfMissing = true)
        {
            if (!mCachedComponent)
            {
                if (!component.TryGetComponent(out mCachedComponent) && addIfMissing)
                    mCachedComponent = component.gameObject.AddComponent<T>();
            }

            return mCachedComponent;
        }
    }
}
