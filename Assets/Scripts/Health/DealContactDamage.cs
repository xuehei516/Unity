using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class DealContactDamage : MonoBehaviour
{
    [Header("碰撞伤害设置")]

    [Tooltip("要处理的碰撞伤害量")]
    [SerializeField] private int contactDamageAmount;

    [Tooltip("受到伤害的层")]
    [SerializeField] private LayerMask layerMask;

	/// <summary>
    /// 是否正在处理碰撞，防止多次碰撞
    /// </summary>
	private bool isColliding = false;

	private void OnTriggerEnter2D(Collider2D collision)
	{
        if (isColliding)
            return;

        ContactDamage(collision);
	}

	private void OnTriggerStay2D(Collider2D collision)
	{
		if (isColliding)
            return;

        ContactDamage(collision);
	}

	/// <summary>
	/// 处理碰撞伤害
	/// </summary>
	private void ContactDamage(Collider2D collision)
    {
		// 位运算得到碰撞对象的层掩码
		int collisionObjectLayerMask = (1 << collision.gameObject.layer);

		// 如果碰撞对象的层掩码不在指定的层掩码中，则返回
		if ((layerMask.value & collisionObjectLayerMask) == 0)
            return;

        ReceiveContactDamage receiveContactDamage = collision.GetComponent<ReceiveContactDamage>();

        if (receiveContactDamage != null)
        {
            isColliding = true;

            Invoke("ResetContactCollision", Settings.contactDamageCollisionResetDelay);

            receiveContactDamage.TakeContactDamage(contactDamageAmount);
		}
	}

    private void ResetContactCollision()
    {
        isColliding = false;
	}
}
