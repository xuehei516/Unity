using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class Table : MonoBehaviour, IUseable
{
	[Header("物品质量")]

	[Tooltip("物品的质量")]
    [SerializeField] private float itemMass;

    private BoxCollider2D boxCollider2D;
    private Animator animator;
    private Rigidbody2D rigidBody2D;
	/// <summary>
	/// 是否已使用
	/// </summary>
	private bool itemUsed = false;

	private void Awake()
	{
		boxCollider2D = GetComponent<BoxCollider2D>();
		animator = GetComponent<Animator>();
		rigidBody2D = GetComponent<Rigidbody2D>();
	}

	/// <summary>
	/// 使用物品方法
	/// </summary>
	public void UseItem()
	{
		if (!itemUsed)
		{
			Bounds bounds = boxCollider2D.bounds;

			// 获取玩家位置与物品边界的最近点
			Vector3 closePointToPlayer = bounds.ClosestPoint(GameManager.Instance.GetPlayer().GetPlayerPosition());
		
			if (closePointToPlayer.x == bounds.max.x)
			{
				animator.SetBool(Settings.flipLeft, true);
			}
			else if (closePointToPlayer.x == bounds.min.x)
			{
				animator.SetBool(Settings.flipRight, true);
			}
			else if (closePointToPlayer.y == bounds.max.y)
			{
				animator.SetBool(Settings.flipDown, true);
			}
			else if (closePointToPlayer.y == bounds.min.y)
			{
				animator.SetBool(Settings.flipUp, true);
			}

			gameObject.layer = LayerMask.NameToLayer("Environment");// 设置层编号
			rigidBody2D.mass = itemMass;
			itemUsed = true;

			SoundEffectManager.Instance.PlaySoundEffect(GameResources.Instance.tableFlipSoundEffectSO);
		}
	}
}
