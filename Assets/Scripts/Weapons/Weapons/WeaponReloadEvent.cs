using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class WeaponReloadEvent : MonoBehaviour
{
    public event Action<WeaponReloadEvent, WeaponReloadEventArgs> OnWeaponReload;

	/// <summary>
    /// 调用已装弹事件，传入已装弹的武器
    /// </summary>
    /// <param name="weapon"></param>
	public void CallWeaponReloadEvent(Weapon weapon)
    {
        OnWeaponReload?.Invoke(this, new WeaponReloadEventArgs()
        {
            weapon = weapon 
        });
    }
}

public class WeaponReloadEventArgs : EventArgs
{
    public Weapon weapon;
}
