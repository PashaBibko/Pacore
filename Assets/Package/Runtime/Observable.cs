using System;
using System.Collections.Generic;

namespace Pacore
{
    public class Observable<T>
    {
        private readonly Action<T> mOnChange;
        private T mValue;

        public Observable(Action<T> onChange, T initial = default(T))
        {
            mOnChange = onChange;
            mValue = initial;
        }

        public T Value
        {
            get => mValue;
            set
            {
                if (EqualityComparer<T>.Default.Equals(mValue, value)) return;
                mValue = value;
                
                mOnChange.Invoke(value);
            }
        }
    }
}
