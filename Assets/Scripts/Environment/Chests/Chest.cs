using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(MaterializeEffect))]
public class Chest : MonoBehaviour, IUseable
{
    [Tooltip("材质化颜色")]
    [ColorUsage(false, true)]
    [SerializeField] private Color materializeColor;

    [Tooltip("材质化时间")]
    [SerializeField] private float materializeTime = 3f;

    [Tooltip("物品生成点")]
    [SerializeField] private Transform itemSpawnPoint;

    [SerializeField] private int healthPercent;
	[SerializeField] private WeaponDetailsSO weaponDetailsSO;
	[SerializeField] private int ammoPercent;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private MaterializeEffect materializeEffect;
    private TextMeshPro messageTextTMP;

	/// <summary>
    /// 是否已经被实体化，可用
    /// </summary>
	[SerializeField] private bool isEnabled = false;
    /// <summary>
    /// 宝箱状态
    /// </summary>
    private ChestState chestState = ChestState.closed;
    /// <summary>
    /// 宝箱存放的游戏对象
    /// </summary>
    private GameObject chestItemGameObject;
	/// <summary>
    /// 存放对象的chestItem组件
    /// </summary>
	private ChestItem chestItem;

	private void Awake()
	{
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        materializeEffect = GetComponent<MaterializeEffect>();
        messageTextTMP = GetComponent<TextMeshPro>();
	}

	private void Start()
	{
		Initialize(false, healthPercent, weaponDetailsSO, ammoPercent);
	}

	public void Initialize(bool isNeedMaterialize, int healthPercent, WeaponDetailsSO weaponDetailsSO, int ammoPercent)
	{
		this.healthPercent = healthPercent;
        this.weaponDetailsSO = weaponDetailsSO;
        this.ammoPercent = ammoPercent;

        if (!isNeedMaterialize)
        {
            isEnabled = true;
        }
        else
        {
            StartCoroutine(MaterializeChest());
        }
	}

    private IEnumerator MaterializeChest()
    {
        SpriteRenderer[] spriteRendererArray = new SpriteRenderer[] { spriteRenderer };

        yield return materializeEffect.MaterializeRoutine(GameResources.Instance.materializeShader, materializeColor, materializeTime, spriteRendererArray, GameResources.Instance.litMaterial);

        isEnabled = true;

	}

    public void UseItem()
    {
		if (!isEnabled)
		{
            return;
		}

		// 使用物品时根据宝箱状态执行不同的操作
		switch (chestState)
        {
            case ChestState.closed:
                OpenChest();
                break;

            case ChestState.healthItem:
                CollectHealthItem();
                break;

            case ChestState.ammoItem:
                CollectAmmoItem();
                break;

            case ChestState.weaponItem:
                CollectWeaponItem();
                break;

            case ChestState.empty:
                break;
		}
	}

	

	/// <summary>
	/// 开启宝箱
	/// </summary>
	private void OpenChest()
    {
        animator.SetBool(Settings.use, true);

        SoundEffectManager.Instance.PlaySoundEffect(GameResources.Instance.chestOpenSoundEffectSO);
	
        if (weaponDetailsSO != null)
        {
            if (GameManager.Instance.GetPlayer().IsWeaponHeldByPlayer(weaponDetailsSO))
            {
                weaponDetailsSO = null;
            }
        }

        UpdateChestState();
    }

	/// <summary>
	/// 收集生命物品
    /// </summary>
	private void CollectHealthItem()
	{
		if (chestItem != null && !chestItem.isItemMaterialized)
		{
			return;
		}


		GameManager.Instance.GetPlayer().health.AddHealth(healthPercent);

		SoundEffectManager.Instance.PlaySoundEffect(GameResources.Instance.healthPickUp);

		healthPercent = 0;
		Destroy(chestItemGameObject);

		UpdateChestState();
	}

	/// <summary>
    /// 收集弹药物品
    /// </summary>
	private void CollectAmmoItem()
	{
		if (chestItem != null && !chestItem.isItemMaterialized)
		{
			return;
		}

		Player player = GameManager.Instance.GetPlayer();

		player.reloadWeaponEvent.CallReloadWeaponEvent(player.activeWeapon.GetCurrentWeapon(), ammoPercent);

		SoundEffectManager.Instance.PlaySoundEffect(GameResources.Instance.ammoPickUp);

		ammoPercent = 0;
		Destroy(chestItemGameObject);

		UpdateChestState();
	}

	/// <summary>
	/// 收集武器物品
	/// </summary>
	private void CollectWeaponItem()
	{
		if (chestItem != null && !chestItem.isItemMaterialized)
		{
			return;
		}

		if (!GameManager.Instance.GetPlayer().IsWeaponHeldByPlayer(weaponDetailsSO))
		{
			GameManager.Instance.GetPlayer().AddWeaponToPlayer(weaponDetailsSO);

			SoundEffectManager.Instance.PlaySoundEffect(GameResources.Instance.weaponPickUp);
		}
		else
		{
			StartCoroutine(DisplayMessage("你已经拥有这件武器了", 2f));
		}

		weaponDetailsSO = null;
		Destroy(chestItemGameObject);

		UpdateChestState();
	}

	/// <summary>
	/// 更新宝箱状态，根据healthPercent、ammoPercent和weaponDetailsSO的值来确定宝箱中存放的物品类型
	/// </summary>
	private void UpdateChestState()
    {
		if (healthPercent != 0)
		{
            chestState = ChestState.healthItem;
            InstantiateHealthItem();
		}
        else if (ammoPercent != 0)
        {
            chestState = ChestState.ammoItem;
            InstantiateAmmoItem();
        }
        else if (weaponDetailsSO != null)
        {
            chestState = ChestState.weaponItem;
            InstantiateWeaponItem();
        }
        else
        {
            chestState = ChestState.empty;
		}
	}

    /// <summary>
    /// 实例并初始化生命物品
    /// </summary>
	private void InstantiateHealthItem()
    {
        InstantiateItem();

        chestItem.Initialize(GameResources.Instance.heartIcon, healthPercent.ToString() + "%", Vector3.zero, materializeColor);
	}

    private void InstantiateAmmoItem()
    {
        InstantiateItem();
        chestItem.Initialize(GameResources.Instance.ammoIcon, ammoPercent.ToString() + "%", Vector3.zero, materializeColor);
	}

    
    private void InstantiateWeaponItem()
    {
        InstantiateItem();
        chestItem.Initialize(weaponDetailsSO.weaponSprite, weaponDetailsSO.weaponName, new Vector3(-0.4f, 0, 0), materializeColor);
    }
    

    private IEnumerator DisplayMessage(string message , float durationTime)
    {
		messageTextTMP.text = message;

        yield return new WaitForSeconds(durationTime);

		messageTextTMP.text = "";
	}

	/// <summary>
	/// 实例化物品
	/// </summary>
	private void InstantiateItem()
    {
        chestItemGameObject = Instantiate(GameResources.Instance.chestItemPrefab, itemSpawnPoint);

		chestItem = chestItemGameObject.GetComponent<ChestItem>();
	}
}
