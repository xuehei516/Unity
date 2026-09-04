using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponDetails_", menuName = "Scriptable Objects/Weapons/Weapon Details")]
public class WeaponDetailsSO : ScriptableObject
{
    [Space(10)]
    [Header("武器基础详情")]

    [Tooltip("武器名称")]
    public string weaponName;
    [Tooltip("武器精灵,确保勾选 generate physics shape")]
    public Sprite weaponSprite;

    [Space(10)]
    [Header("武器构造")]

    [Tooltip("武器发射位置")]
    public Vector3 weaponShootPosition;
    [Tooltip("当前武器使用的弹药")]
    public AmmoDetailsSO weaponCurrentAmmoSO;
    
    [Space(10)]
    [Header("武器操作数值")]
    
    [Tooltip("是否拥有无限弹药")]
    public bool hasInfiniteAmmo = false;
    [Tooltip("是否拥有无限弹夹容量")]
    public bool hasInfiniteClipCapacity = false;
    [Tooltip("武器弹夹弹药容量")]
    public int weaponClipAmmoCapacity = 6;
    [Tooltip("武器总弹药容量")]
	public int weaponAmmoCapacity = 100;
    [Tooltip("武器开火速率,0.2表示0.2s射击一次")]
	public float weaponFireRate = 0.2f;
    [Tooltip("武器预充能时间,0表示不需要预充能")]
	public float weaponPrechargeTime = 0f;
    [Tooltip("武器装填时间,0表示不需要装填")]
	public float weaponReloadTime = 0f;

    [Space(10)]
    [Header("武器音效")]

    [Tooltip("武器开火音效")]
	public SoundEffectSO weaponFiringSoundEffect;

    [Tooltip("武器装弹音效")]
	public SoundEffectSO weaponReloadingSoundEffect;

    [Space(10)]
    [Header("武器射击特效")]

    [Tooltip("武器射击特效")]
	public WeaponShootEffectSO WeaponShootEffect;

#if UNITY_EDITOR
	private void OnValidate()
	{
		HelperUtilities.ValidateCheckEmptyString(this, nameof(weaponName), weaponName);
        HelperUtilities.ValidateCheckNullValue(this, nameof(weaponCurrentAmmoSO), weaponCurrentAmmoSO);
        HelperUtilities.ValidateCheckPositiveValue(this, nameof(weaponFireRate), weaponFireRate, false);
        HelperUtilities.ValidateCheckPositiveValue(this, nameof(weaponPrechargeTime), weaponPrechargeTime, true);
	    
        if (!hasInfiniteAmmo)
        {
            HelperUtilities.ValidateCheckPositiveValue(this,nameof(weaponAmmoCapacity), weaponAmmoCapacity, false);
        }

        if (!hasInfiniteClipCapacity)
        {
            HelperUtilities.ValidateCheckPositiveValue(this,nameof(weaponClipAmmoCapacity), weaponClipAmmoCapacity, false);
		}
    }
#endif
}
