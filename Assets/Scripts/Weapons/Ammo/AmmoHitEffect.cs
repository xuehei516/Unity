using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class AmmoHitEffect : MonoBehaviour
{
    private ParticleSystem ammoHitEffectParticleSystem;

	private void Awake()
	{
		ammoHitEffectParticleSystem = GetComponent<ParticleSystem>();
	}

	/// <summary>
	/// 初始化子弹击中特效
	/// </summary>
	/// <param name="ammoHitEffectSO"></param>
	public void SetAmmoHitEffect(AmmoHitEffectSO ammoHitEffectSO)
	{
		SetHitColorGradient(ammoHitEffectSO.colorGradient);

		SetHitEffectParticleStartingValues(ammoHitEffectSO);

		SetHitEffectParticleEmission(ammoHitEffectSO);

		SetHitEffectParticleSprite(ammoHitEffectSO.sprite);

		SetHitEffectVelocityOverLifetime(ammoHitEffectSO.velocityOverLifetimeMin, ammoHitEffectSO.velocityOverLifetimeMax);
	}

	/// <summary>
	/// 设置特效粒子颜色渐变
	/// </summary>
	/// <param name="gradient"></param>
	private void SetHitColorGradient(Gradient gradient)
	{
		ParticleSystem.ColorOverLifetimeModule colorOverLifetimeModule = ammoHitEffectParticleSystem.colorOverLifetime;
		
		colorOverLifetimeModule.color = gradient;
	}

	/// <summary>
	/// 设置特效粒子的主体模块的初始值
	/// </summary>
	/// <param name="ammoHitEffectSO"></param>
	private void SetHitEffectParticleStartingValues(AmmoHitEffectSO ammoHitEffectSO)
	{
		ParticleSystem.MainModule mainModule = ammoHitEffectParticleSystem.main;

		mainModule.duration = ammoHitEffectSO.duration;
		mainModule.startSize = ammoHitEffectSO.startParticleSize;
		mainModule.startSpeed = ammoHitEffectSO.startParticleSpeed;
		mainModule.startLifetime = ammoHitEffectSO.startLifetime;
		mainModule.gravityModifier = ammoHitEffectSO.effectGravity;
		mainModule.maxParticles = ammoHitEffectSO.maxParticleNumber;
	}

	/// <summary>
	/// 设置特效粒子的发射模块的发射率（每秒发射的粒子数）和爆发粒子数
	/// </summary>
	/// <param name="ammoHitEffectSO"></param>
	private void SetHitEffectParticleEmission(AmmoHitEffectSO ammoHitEffectSO)
	{
		ParticleSystem.EmissionModule emissionModule = ammoHitEffectParticleSystem.emission;

		emissionModule.rateOverTime = ammoHitEffectSO.emissionRate;

		ParticleSystem.Burst burst = new ParticleSystem.Burst(0f, ammoHitEffectSO.burstParticleNumber);
		emissionModule.SetBursts(new ParticleSystem.Burst[] { burst });
	}

	/// <summary>
	/// 设置特效粒子的精灵图
	/// </summary>
	/// <param name="sprite"></param>
	private void SetHitEffectParticleSprite(Sprite sprite)
	{
		ParticleSystem.TextureSheetAnimationModule textureSheetAnimationModule = ammoHitEffectParticleSystem.textureSheetAnimation;
		
		textureSheetAnimationModule.SetSprite(0, sprite);
	}

	/// <summary>
	/// 设置特效粒子在生命周期内的速度范围
	/// </summary>
	/// <param name="minVelocity"></param>
	/// <param name="maxVelocity"></param>
	private void SetHitEffectVelocityOverLifetime(Vector3 minVelocity, Vector3 maxVelocity)
	{
		ParticleSystem.VelocityOverLifetimeModule velocityOverLifetimeModule = ammoHitEffectParticleSystem.velocityOverLifetime;
		
		velocityOverLifetimeModule.x = new ParticleSystem.MinMaxCurve(minVelocity.x, maxVelocity.x);
		velocityOverLifetimeModule.y = new ParticleSystem.MinMaxCurve(minVelocity.y, maxVelocity.y);
		velocityOverLifetimeModule.z = new ParticleSystem.MinMaxCurve(minVelocity.z, maxVelocity.z);
	}
}
