using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "PlayerDetails_", menuName = "Scriptable Objects/Player/Player Details")]
public class PlayerDetailsSO : ScriptableObject
{
	[Header("玩家基本细节")]

	[Tooltip("玩家角色名称")]
	public string playerCharacterName;
	[Tooltip("玩家角色预制体")]
	public GameObject playerPrefab;
	[Tooltip("玩家角色动画控制器")]
	public RuntimeAnimatorController runtimeAnimatorController;


	[Header("玩家生命值")]

	[Tooltip("玩家初始生命值")]
	public int playerHealthAmount;

	[Header("武器")]

	[Tooltip("玩家初始武器")]
	public WeaponDetailsSO startingWeapon;
	[Tooltip("玩家初始武器列表")]
	public List<WeaponDetailsSO> startingWeaponList;

	[Header("其他玩家细节")]

	[Tooltip("玩家用于小地图的图标")]
	public Sprite playerMiniMapIcon;
	[Tooltip("玩家手部精灵图")]
	public Sprite playerHandSprite;

	[Header("玩家无敌设置")]

	[Tooltip("玩家受到伤害后是否无敌")]
	public bool isImmuneAfterHit = false;

	[Tooltip("无敌效果着色器")]
	public Shader immuneShader;

	[Tooltip("玩家受到伤害后无敌的时间")]
	public float immuneAfterHitTime = 1f;
#if UNITY_EDITOR
	private void OnValidate()
	{
		HelperUtilities.ValidateCheckEmptyString(this, nameof(playerCharacterName), playerCharacterName);
		HelperUtilities.ValidateCheckNullValue(this, nameof(playerPrefab), playerPrefab);
		HelperUtilities.ValidateCheckPositiveValue(this, nameof(playerHealthAmount), playerHealthAmount, false);
		HelperUtilities.ValidateCheckNullValue(this, nameof(runtimeAnimatorController), runtimeAnimatorController);
		HelperUtilities.ValidateCheckNullValue(this, nameof(playerMiniMapIcon), playerMiniMapIcon);
		HelperUtilities.ValidateCheckNullValue(this, nameof(playerHandSprite), playerHandSprite);
		HelperUtilities.ValidateCheckNullValue(this, nameof(startingWeapon), startingWeapon);
		HelperUtilities.ValidateCheckEnumerableValues(this, nameof(startingWeaponList), startingWeaponList);
	}
#endif
}
