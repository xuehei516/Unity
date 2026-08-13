using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class DestroyedEvent : MonoBehaviour
{
	/// <summary>
    /// 销毁事件，在对象被销毁时调用
    /// </summary>
	public event Action<DestroyedEvent, DestroyedEventArgs> OnDestroyed;

	/// <summary>
	/// 调用销毁事件，传入玩家是否死亡的参数
	/// </summary>
	public void CallDestroyedEvent(bool playerDied)
    {
        OnDestroyed?.Invoke(this, new DestroyedEventArgs()
        {
            playerDied = playerDied
		});
    }
}

public class DestroyedEventArgs : EventArgs
{
    /// <summary>
    /// 玩家死亡
    /// </summary>
    public bool playerDied;
}
