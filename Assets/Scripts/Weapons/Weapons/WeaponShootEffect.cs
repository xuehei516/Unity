using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class WeaponShootEffect : MonoBehaviour
{
    private ParticleSystem shootEffectParticleSystem;

	private void Awake()
	{
		shootEffectParticleSystem = GetComponent<ParticleSystem>();
	}

	/// <summary>
	/// 根据传入的WeaponShootEffectSO，aimAngle射击角度设置武器射击特效
	/// </summary>
	/// <param name="weaponShootEffectSO"></param>
	/// <param name="aimAngle"></param>
	public void SetWeaponShootEffect(WeaponShootEffectSO weaponShootEffectSO,float aimAngle)
	{
		SetShootColorGradient(weaponShootEffectSO.colorGradient);

		SetShootEffectParticleStartingValues(weaponShootEffectSO);

		SetShootEffectParticleEmission(weaponShootEffectSO);

		SetEmmitterRotation(aimAngle);

		SetShootEffectParticleSprite(weaponShootEffectSO.sprite);

		SetShootEffectVelocityOverLifetime(weaponShootEffectSO.velocityOverLifetimeMin, weaponShootEffectSO.velocityOverLifetimeMax);
	}

	/// <summary>
	/// 设置特效粒子颜色渐变
	/// </summary>
	/// <param name="gradient"></param>
	private void SetShootColorGradient(Gradient gradient)
	{
		ParticleSystem.ColorOverLifetimeModule colorOverLifetimeModule = shootEffectParticleSystem.colorOverLifetime;
		colorOverLifetimeModule.color = gradient;
	}

	/// <summary>
	/// 设置特效粒子的主体模块的初始值
	/// </summary>
	/// <param name="weaponShootEffectSO"></param>
	private void SetShootEffectParticleStartingValues(WeaponShootEffectSO weaponShootEffectSO)
	{
		ParticleSystem.MainModule mainModule = shootEffectParticleSystem.main;

		// 设置粒子系统的持续时间
		mainModule.duration = weaponShootEffectSO.duration;

		// 设置粒子系统的初始大小
		mainModule.startSize = weaponShootEffectSO.startParticleSize;

		// 设置粒子系统的初始速度
		mainModule.startSpeed = weaponShootEffectSO.startParticleSpeed;

		// 设置粒子系统的初始生命周期
		mainModule.startLifetime = weaponShootEffectSO.startLifetime;

		// 设置粒子系统的重力影响
		mainModule.gravityModifier = weaponShootEffectSO.effectGravity;

		// 设置粒子系统的最大粒子数
		mainModule.maxParticles = weaponShootEffectSO.maxParticleNumber;
	}

	/// <summary>
	/// 设置特效粒子的发射模块的发射率（每秒发射的粒子数）和爆发粒子数
	/// </summary>
	/// <param name="weaponShootEffectSO"></param>
	private void SetShootEffectParticleEmission(WeaponShootEffectSO weaponShootEffectSO)
	{
		ParticleSystem.EmissionModule emissionModule = shootEffectParticleSystem.emission;

		ParticleSystem.Burst burst = new ParticleSystem.Burst(0f, weaponShootEffectSO.burstParticleNumber);
		emissionModule.SetBurst(0, burst);

		emissionModule.rateOverTime = weaponShootEffectSO.emissionRate;
	}
	/// <summary>
	/// 设置特效粒子的精灵图
	/// </summary>
	/// <param name="sprite"></param>
	private void SetShootEffectParticleSprite(Sprite sprite)
	{
		ParticleSystem.TextureSheetAnimationModule textureSheetAnimationModule = shootEffectParticleSystem.textureSheetAnimation;
		
		textureSheetAnimationModule.SetSprite(0, sprite);
	}

	/// <summary>
	/// 设置特效旋转角度
	/// </summary>
	/// <param name="aimAngle"></param>
	private void SetEmmitterRotation(float aimAngle)
	{
		transform.rotation = Quaternion.Euler(0f, 0f, aimAngle);
	}

	/// <summary>
	/// 设置特效粒子在生命周期内的速度范围
	/// </summary>
	/// <param name="minVelocity"></param>
	/// <param name="maxVelocity"></param>
	private void SetShootEffectVelocityOverLifetime(Vector3 minVelocity, Vector3 maxVelocity)
	{
		ParticleSystem.VelocityOverLifetimeModule velocityOverLifetimeModule = shootEffectParticleSystem.velocityOverLifetime;

		ParticleSystem.MinMaxCurve minMaxCurveX = new ParticleSystem.MinMaxCurve();
		minMaxCurveX.mode = ParticleSystemCurveMode.TwoConstants;
		minMaxCurveX.constantMin = minVelocity.x;
		minMaxCurveX.constantMax = maxVelocity.x;

		velocityOverLifetimeModule.x = minMaxCurveX;


		ParticleSystem.MinMaxCurve minMaxCurveY = new ParticleSystem.MinMaxCurve();
		minMaxCurveY.mode = ParticleSystemCurveMode.TwoConstants;
		minMaxCurveY.constantMin = minVelocity.y;
		minMaxCurveY.constantMax = maxVelocity.y;

		velocityOverLifetimeModule.y = minMaxCurveY;
	}
}
