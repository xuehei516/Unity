using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class WeaponFiredEvent : MonoBehaviour
{
    public event Action<WeaponFiredEvent,WeaponFiredEventArgs> OnWeaponFired;

	/// <summary>
    /// 调用武器开火事件，传入参数一个武器
    /// </summary>
    /// <param name="weapon"></param>
	public void CallWeaponFiredEvent(Weapon weapon)
    {
        OnWeaponFired?.Invoke(this, new WeaponFiredEventArgs()
        {
            weapon = weapon
		});
    }
}

public class WeaponFiredEventArgs : EventArgs
{
    public Weapon weapon;
}