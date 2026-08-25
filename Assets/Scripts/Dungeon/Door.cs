using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animator))]
[DisallowMultipleComponent]
public class Door : MonoBehaviour
{
    [Tooltip("门对象上的碰撞体组件")]
    [SerializeField] private BoxCollider2D doorCollider;

    [HideInInspector] public bool isBossRoomDoor = false;
    /// <summary>
    /// 开关门触发器
    /// </summary>
    private BoxCollider2D doorTrigger;
    private bool isOpen = false;
	/// <summary>
    /// 标记门是否曾经被打开过，用于在解锁后自动打开门
    /// </summary>
	private bool previouslyOpened = false;
    private Animator animator;

	private void Awake()
	{
        doorCollider.enabled = false;

        animator = GetComponent<Animator>();
        doorTrigger = GetComponent<BoxCollider2D>();
	}

	private void OnEnable()
	{
		//父房间被禁用时，动画参数会被重置，所以在启用时重新设置动画参数
		animator.SetBool(Settings.open, isOpen);
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.tag == Settings.playerTag || collision.tag == Settings.playerWeapon)
        {
            OpenDoor();
		}
	}

    /// <summary>
    /// 开门
    /// </summary>
    public void OpenDoor()
    {
		if (!isOpen)
		{
            isOpen = true;
            previouslyOpened = true;
            //关闭实体碰撞体（允许通行）和触发器（不需要再次触发）
            doorCollider.enabled = false;
            doorTrigger.enabled = false;

            animator.SetBool(Settings.open, true);

            if (GameResources.Instance.doorOpenCloseSoundEffectSO != null)
            {
                SoundEffectManager.Instance.PlaySoundEffect(GameResources.Instance.doorOpenCloseSoundEffectSO);
			}
		}
	}

	/// <summary>
    /// 锁门，不允许触发开关
    /// </summary>
	public void LockDoor()
    {
        isOpen = false;
        doorCollider.enabled = true;
        doorTrigger.enabled = false;

        animator.SetBool(Settings.open, false);
	}

	/// <summary>
    /// 解锁门（允许再次触发打开门）
    /// </summary>
	public void UnlockDoor()
    {
        doorCollider.enabled = false;
        doorTrigger.enabled = true;

        //如果之前打开过门，则再次打开门
        if (previouslyOpened)
        {
            isOpen = false;
            OpenDoor();
		}
	}

#if UNITY_EDITOR
	private void OnValidate()
	{
		HelperUtilities.ValidateCheckNullValue(this, nameof(doorCollider), doorCollider);
	}

#endif

}
