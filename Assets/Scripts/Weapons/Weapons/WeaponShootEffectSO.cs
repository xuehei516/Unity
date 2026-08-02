using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponShootEffect_", menuName = "Scriptable Objects/Weapons/Weapon Shoot Effect")]
public class WeaponShootEffectSO : ScriptableObject
{
	[Space(10)]
	[Header("武器射击特效详情")]



	#region 主模块
	[Header("主模块")]

	[Tooltip("持续时间")]
	public float duration = 0.5f;

	[Tooltip("起始粒子大小")]
	public float startParticleSize = 0.25f;

	[Tooltip("起始粒子速度")]
	public float startParticleSpeed = 3f;

	[Tooltip("粒子生命周期")]
	public float startLifetime = 0.5f;

	[Tooltip("粒子重力")]
	public float effectGravity = -0.01f;

	[Tooltip("最大粒子数量")]
	public int maxParticleNumber = 100;
	#endregion

	#region Emission模块
	[Header("Emission模块")]

	[Tooltip("粒子发射速率")]
	public int emissionRate = 100;

	[Tooltip("爆发粒子数量")]
	public float burstParticleNumber = 20;
	#endregion

	#region Color over Lifetime模块
	[Header("Color over Lifetime模块")]

	[Tooltip("颜色渐变")]
	public Gradient colorGradient;
	#endregion

	#region Texture Sheet Animation模块
	[Header("Texture Sheet Animation模块")]

	[Tooltip("粒子精灵图")]
	public Sprite sprite;
	#endregion

	#region Velocity over Lifetime模块
	[Header("Velocity over Lifetime模块")]

	[Tooltip("粒子速度随时间变化的最小值")]
	public Vector3 velocityOverLifetimeMin;

	[Tooltip("粒子速度随时间变化的最大值")]
	public Vector3 velocityOverLifetimeMax;
	#endregion

	[Header("武器射击特效预制体")]

	[Tooltip("武器射击特效预制体")]
	public GameObject weaponShootEffectPrefab;
}
