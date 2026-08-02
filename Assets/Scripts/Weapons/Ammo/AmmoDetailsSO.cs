using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AmmoDetails_", menuName = "Scriptable Objects/Weapons/Ammo Details")]
public class AmmoDetailsSO : ScriptableObject
{
    [Space(10)]
    [Header("基本弹药详情")]

    [Tooltip("弹药名称")]
	public string ammoName;
    [Tooltip("是否是玩家弹药")]
    public bool isPlayerAmmo;

    [Space(10)]
    [Header("弹药精灵，预制体和材质")]

    [Tooltip("弹药精灵")]
    public Sprite ammoSprite;
    [Tooltip("弹药预制体数组，一把枪可以使用多种弹药")]
	public GameObject[] ammoPrefabArray;
    [Tooltip("弹药材质")]
	public Material ammoMaterial;
    [Tooltip("弹药充能时间")]
	public float ammoChargeTime = 0.1f;
    [Tooltip("弹药充能材质")]
    public Material ammoChargeMaterial;

	[Header("弹药命中特效详情")]
	public AmmoHitEffectSO ammoHitEffectSO;

	[Space(10)]
    [Header("弹药基础参数")]

    [Tooltip("弹药伤害")]
	public int ammoDamage = 1;
    [Tooltip("弹药最小飞行速度")]
	public float ammoSpeedMin = 20f;
    [Tooltip("弹药最大飞行速度")]
    public float ammoSpeedMax = 20f;
    [Tooltip("弹药射程")]
	public float ammoRange = 20f;
    [Tooltip("弹药旋转速度")]
	public float ammoRotationSpeed = 1f;

    [Space(10)]
    [Header("弹药散布详情")]

    [Tooltip("弹药散布最小角度")]
	public float ammoSpreadMin = 0f;
    [Tooltip("弹药散布最大角度")]
	public float ammoSpreadMax = 0f;

    [Space(10)]
    [Header("弹药生成详情")]

    [Tooltip("弹药生成最小数量")]
	public int ammoSpawnAmountMin = 1;
    [Tooltip("弹药生成最大数量")]
	public int ammoSpawnAmountMax = 1;
    [Tooltip("弹药生成间隔最小时间,单位秒")]
	public float ammoSpawnIntervalMin = 0f;
    [Tooltip("弹药生成间隔最大时间,单位秒")]
    public float ammoSpawnIntervalMax = 0f;

    [Space(10)]
    [Header("弹药轨迹详情")]

    [Tooltip("是否需要弹药轨迹")]
	public bool isAmmoTrail = false;
    [Tooltip("弹药轨迹持续时间,单位秒")]
	public float ammoTrailTime = 3f;
    [Tooltip("弹药轨迹材质")]
	public Material ammoTrailMaterial;
    [Tooltip("弹药轨迹起始宽度")]
	[Range(0f, 1f)]public float ammoTrailStartWidth;//range在unity编辑器中会显示一个滑动条，限制在0-1之间
    [Tooltip("弹药轨迹结束宽度")]
    [Range(0f, 1f)]public float ammoTrailEndWidth;

    

#if UNITY_EDITOR
	private void OnValidate()
	{
        HelperUtilities.ValidateCheckEmptyString(this, nameof(ammoName), ammoName);
        HelperUtilities.ValidateCheckNullValue(this, nameof(ammoSprite), ammoSprite);
        HelperUtilities.ValidateCheckEnumerableValues(this, nameof(ammoPrefabArray), ammoPrefabArray);
        HelperUtilities.ValidateCheckNullValue(this, nameof(ammoMaterial), ammoMaterial);
		if (ammoChargeTime > 0f)
        {
            HelperUtilities.ValidateCheckNullValue(this, nameof(ammoChargeMaterial), ammoChargeMaterial);
        }
        HelperUtilities.ValidateCheckPositiveValue(this, nameof(ammoDamage), ammoDamage, false);
        HelperUtilities.ValidateCheckPositiveRange(this, nameof(ammoSpeedMin), ammoSpeedMin, nameof(ammoSpeedMax), ammoSpeedMax, false);
        HelperUtilities.ValidateCheckPositiveValue(this, nameof(ammoRange), ammoRange, false);
        HelperUtilities.ValidateCheckPositiveRange(this, nameof(ammoSpreadMin),ammoSpreadMin,nameof(ammoSpreadMax), ammoSpreadMax, true);
        HelperUtilities.ValidateCheckPositiveRange(this, nameof(ammoSpawnAmountMin), ammoSpawnAmountMin, nameof(ammoSpawnAmountMax), ammoSpawnAmountMax, false);
        HelperUtilities.ValidateCheckPositiveRange(this, nameof(ammoSpawnIntervalMin), ammoSpawnIntervalMin, nameof(ammoSpawnIntervalMax), ammoSpawnIntervalMax, false);
        if (isAmmoTrail)
        {
            HelperUtilities.ValidateCheckPositiveValue(this, nameof(ammoTrailTime), ammoTrailTime, false);
            HelperUtilities.ValidateCheckNullValue(this, nameof(ammoTrailMaterial), ammoTrailMaterial);
            HelperUtilities.ValidateCheckPositiveValue(this, nameof(ammoTrailStartWidth), ammoTrailStartWidth,false);
            HelperUtilities.ValidateCheckPositiveValue(this, nameof(ammoTrailEndWidth), ammoTrailEndWidth,false);
        }
	}
#endif
}
