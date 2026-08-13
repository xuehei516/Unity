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
	/// <summary>
	/// 无敌协程
	/// </summary>
	private Coroutine immunityCoroutine;
	/// <summary>
	/// 是否受击后无敌
	/// </summary>
	private bool isImmuneAfterHit = false;
	/// <summary>
	/// 无敌时间
	/// </summary>
	private float immunityTime = 0f;
	private SpriteRenderer spriteRenderer;
	/// <summary>
	/// 精灵闪烁间隔
	/// </summary>
	private const float spriteFlashInterval = 0.2f;

	private Player player;
	private Enemy enemy;

	private HealthEvent healthEvent;

	private void Awake()
	{
		healthEvent = GetComponent<HealthEvent>();
	}

	private void Start()
	{
		player = GetComponent<Player>();
		enemy = GetComponent<Enemy>();

		CallHealthEvent(0);

		if (player != null)
		{
			if(player.playerDetails.isImmuneAfterHit)
			{
				isImmuneAfterHit = player.playerDetails.isImmuneAfterHit;
				immunityTime = player.playerDetails.immuneAfterHitTime;
				spriteRenderer = player.spriteRenderer;
			}
		}
		else if(enemy !=null)
		{
			if (enemy != null)
			{
				isImmuneAfterHit = enemy.enemyDetailsSO.isImmuneAfterHit;
				immunityTime = enemy.enemyDetailsSO.hitImmunityTime;
				spriteRenderer = enemy.spriteRendererArray[0];
			}
		}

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

			PostHitImmunity();
		}
	}

	/// <summary>
	/// 受击无敌过程
	/// </summary>
	private void PostHitImmunity()
	{
		if(isImmuneAfterHit)
		{
			if (immunityCoroutine !=null)
			{
				StopCoroutine(immunityCoroutine);
			}

			immunityCoroutine = StartCoroutine(PostHitImmunityRoutine(immunityTime, spriteRenderer));
		}
	}

	private IEnumerator PostHitImmunityRoutine(float immunityTime, SpriteRenderer spriteRenderer)
	{
		// 计算时间内闪烁次数
		int iterations = Mathf.RoundToInt(immunityTime / spriteFlashInterval / 2f);

		isDamageable = false;

		while (iterations > 0)
		{
			spriteRenderer.color = Color.red;

			yield return new WaitForSeconds(spriteFlashInterval);

			spriteRenderer.color = Color.white;

			yield return new WaitForSeconds(spriteFlashInterval);

			iterations--;
		}

		isDamageable = true;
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
}
