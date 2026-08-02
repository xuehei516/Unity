using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 角色处于 Idle 状态时触发的事件
[DisallowMultipleComponent]
public class IdleEvent : MonoBehaviour
{
    public event Action<IdleEvent> OnIdle;

	/// <summary>
	/// 调用此方法触发角色处于 Idle 状态时的事件
	/// </summary>
	public void CallIdleEvent()
    {
        OnIdle?.Invoke(this);
	}
}
