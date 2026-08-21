using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health))]
[DisallowMultipleComponent]
public class ReceiveContactDamage : MonoBehaviour
{
	[Tooltip("自身是否有固定的被接触伤害量，如果有则使用自身的伤害量，否则使用传入的伤害量")]
	[SerializeField] private int contactDamageAmount = 0;

    private Health health;
	private void Awake()
	{
		health = GetComponent<Health>();
	}

	public void TakeContactDamage(int damageAmount = 0)
	{
		// 自身是否有固定的被接触伤害量，如果有则使用自身的伤害量，否则使用传入的伤害量
		if (contactDamageAmount > 0)
			damageAmount = contactDamageAmount;

		health.TakeDamage(damageAmount);
	}
}
