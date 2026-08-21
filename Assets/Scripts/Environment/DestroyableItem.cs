using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

[DisallowMultipleComponent]
public class DestroyableItem : MonoBehaviour
{
	[SerializeField] private int startingHealthAmount = 1;

	[SerializeField] private SoundEffectSO destroySoundEffectSO;

	private Animator animator;
	private BoxCollider2D boxCollider2DTrigger;
	private Health health;
	private ReceiveContactDamage receiveContactDamage;

	private HealthEvent healthEvent;

	private void Awake()
	{
		animator = GetComponent<Animator>();
		boxCollider2DTrigger = GetComponent<BoxCollider2D>();
		health = GetComponent<Health>();
		receiveContactDamage = GetComponent<ReceiveContactDamage>();

		healthEvent = GetComponent<HealthEvent>();
	}

	private void Start()
	{
		health.SetStartingHealth(startingHealthAmount);
	}

	private void OnEnable()
	{
		healthEvent.OnHealthChanged += HealthEvent_OnHealthChanged;
	}

	private void OnDisable()
	{
		healthEvent.OnHealthChanged -= HealthEvent_OnHealthChanged;
	}

	private void HealthEvent_OnHealthChanged(HealthEvent healthEvent, HealthEventArgs healthEventArgs)
	{
		if (healthEventArgs.healthAmount <= 0)
		{
			StartCoroutine(PlayAnimation());
		}
	}

	private IEnumerator PlayAnimation()
	{
		Destroy(boxCollider2DTrigger);

		if (destroySoundEffectSO != null)
		{
			SoundEffectManager.Instance.PlaySoundEffect(destroySoundEffectSO);
		}

		animator.SetBool(Settings.destroy, true);

		// 检查动画状态是否为“Destroyed”，如果不是，则等待下一帧，直到动画状态为“Destroyed”
		while (!animator.GetCurrentAnimatorStateInfo(0).IsName(Settings.stateDestroyed))
		{
			yield return null;
		}

		Destroy(animator);
		Destroy(receiveContactDamage);
		Destroy(health);
		Destroy(healthEvent);
		Destroy(this);
	}
}
