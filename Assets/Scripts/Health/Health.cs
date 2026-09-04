using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(HealthEvent))]
[DisallowMultipleComponent]
public class Health : MonoBehaviour
{
	/// <summary>
	/// 初始生命值
	/// </summary>
	private int startingHealth;
	/// <summary>
	/// 当前生命值
	/// </summary>
	private int currentHealth;
	/// <summary>
	/// 是否能受伤
	/// </summary>
	[HideInInspector] public bool isDamageable = true;
	private Player player;

	private HealthEvent healthEvent;

	private void Awake()
	{
		healthEvent = GetComponent<HealthEvent>();
	}

	private void Start()
	{
		CallHealthEvent(0);

		player = GetComponent<Player>();
	}

	/// <summary>
	/// 受到伤害时调用此方法，传入伤害值
	/// </summary>
	/// <param name="damageAmount"></param>
	public void TakeDamage(int damageAmount)
	{
		bool isRolling = false;

		if (player != null)
			isRolling = player.playerControl.isPlayerRolling;

		if (isDamageable && !isRolling)
		{
			currentHealth -= damageAmount;
			CallHealthEvent(damageAmount);
		}
	}

	/// <summary>
	/// 调用生命值变化事件，传入伤害值
	/// </summary>
	/// <param name="damageAmount"></param>
	private void CallHealthEvent(int damageAmount)
	{
		healthEvent.CallHealthChangedEvent((float)currentHealth / startingHealth, currentHealth, damageAmount);
	}

	/// <summary>
	/// 设置初始生命值
	/// </summary>
	/// <param name="startingHealth"></param>
	public void SetStartingHealth(int startingHealth)
	{
		this.startingHealth = startingHealth;
		currentHealth = startingHealth;
	}

	/// <summary>
	/// 获取初始生命值
	/// </summary>
	/// <returns></returns>
	public int GetStartingHealth()
	{
		return startingHealth;
	}

	/// <summary>
	/// 回复生命值，传入回复百分比（0-100）
	/// </summary>
	/// <param name="healthPercent"></param>
	public void AddHealth(int healthPercent)
	{
		// 计算增加的生命值
		int healthIncrease = Mathf.RoundToInt(startingHealth * healthPercent / 100f);

		int totalHealth = currentHealth + healthIncrease;

		if (totalHealth <= startingHealth)
		{
			currentHealth = totalHealth;
		}
		else
		{
			currentHealth = startingHealth;
		}

		CallHealthEvent(0);
	}
}
