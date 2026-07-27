using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

//封装的事件频道，不实现方法，只取方法与调用
[CreateAssetMenu(menuName="Date/EventChannels/VoidEventChannel",fileName="VoidEventChannel_")]
public class VoidEventChannel : ScriptableObject
{
    event System.Action Delegate;

    public void Broadcast()
    {
        Delegate?.Invoke();
    }
    //事件频道
    public void AddListener(System.Action action)
    {
        Delegate += action;
    }
    public void RemoveListener(System.Action ation)
    {
        Delegate -= ation;
    }
}
