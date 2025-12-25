using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Observer<T>
{
    private T _value;

    public event Action<T,T> OnValueChanged;

    public T Value
    {
        get
        {
            return _value;
        }

        set
        {
            T old = this._value;
            if (old.Equals(value))
            {
                return;
            }
            _value = value;
            OnValueChanged?.Invoke(old,value);
        }
    }

    public Observer(T initialValue = default)
    {
        _value = initialValue;
    }
}
