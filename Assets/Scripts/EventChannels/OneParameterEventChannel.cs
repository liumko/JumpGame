using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OneParameterEventChannel<T> : ScriptableObject
{
    event System.Action<T> Delegate;

    public void Broadcast(T obj)
    {
        Delegate?.Invoke(obj);
    }
    //事件频道
    public void AddListener(System.Action<T> action)
    {
        Delegate += action;
    }
    public void RemoveListener(System.Action<T> ation)
    {
        Delegate -= ation;
    }
}
