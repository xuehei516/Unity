using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class SetActiveWeaponEvent : MonoBehaviour
{
    public event Action<SetActiveWeaponEvent,SetActiveWeaponEventArgs> OnSetActiveWeapon;

    /// <summary>
    /// 调用此方法触发激活武器事件，传入武器
    /// </summary>
    /// <param name="weapon"></param>
    public void CallSetActiveWeaponEvent(Weapon weapon)
    {
        OnSetActiveWeapon?.Invoke(this, new SetActiveWeaponEventArgs()
        {
            weapon = weapon
        });
    }
}

public class SetActiveWeaponEventArgs : EventArgs
{
    public Weapon weapon;
}
