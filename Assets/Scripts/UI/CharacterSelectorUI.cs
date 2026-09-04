using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public class CharacterSelectorUI : MonoBehaviour
{
	[Tooltip("角色选择器的锚点")]
	[SerializeField] private Transform characterSelectorAnchor;
	[Tooltip("玩家名称输入框")]
	[SerializeField] private TMP_InputField playerNameInput;
	[Tooltip("玩家选择预制体")]
	[SerializeField] private GameObject playerSelectionPrefab;
	/// <summary>
	/// 玩家详情列表
	/// </summary>
	private List<PlayerDetailsSO> playerDetailsList;
	/// <summary>
	/// 当前玩家的SO，用于在scene间引用当前玩家
	/// </summary>
	private CurrentPlayerSO currentPlayerSO;
	/// <summary>
	/// 玩家角色游戏对象列表
	/// </summary>
	private List<GameObject> playerCharacterGameObjectList = new List<GameObject>();

	private Coroutine moveCoroutine;
	private int selectedPlayerIndex = 0;
	private float offset = 4;

	private void Awake()
	{
		playerDetailsList = GameResources.Instance.playerDetailsList;

		currentPlayerSO = GameResources.Instance.currentPlayer;
	}

	private void Start()
	{
		for (int i = 0; i < playerDetailsList.Count; i++)
		{
			GameObject playerSelectionObject = Instantiate(playerSelectionPrefab, characterSelectorAnchor);
			playerCharacterGameObjectList.Add(playerSelectionObject);

			playerSelectionObject.transform.localPosition = new Vector3(i * offset, 0f, 0f);

			InitializePlayer(playerSelectionObject, playerDetailsList[i]);
		}

		playerNameInput.text = currentPlayerSO.playerName;

		currentPlayerSO.playerDetails = playerDetailsList[selectedPlayerIndex];
	}

	private void InitializePlayer(GameObject playerSelectionObject, PlayerDetailsSO playerDetailsSO)
	{
		PlayerSelectionUI playerSelectionUI = playerSelectionObject.GetComponent<PlayerSelectionUI>();

		playerSelectionUI.playerHandSpriteRenderer.sprite = playerDetailsSO.playerHandSprite;
		playerSelectionUI.playerWeaponSpriteRenderer.sprite = playerDetailsSO.startingWeapon.weaponSprite;
		playerSelectionUI.playerHandNoWeaponSpriteRenderer.sprite = playerDetailsSO.playerHandSprite;
		playerSelectionUI.animator.runtimeAnimatorController = playerDetailsSO.runtimeAnimatorController;
	}

	public void NextCharacter()
	{
		if (selectedPlayerIndex >= playerDetailsList.Count - 1)
		{
			return;
		}
		selectedPlayerIndex++;

		currentPlayerSO.playerDetails = playerDetailsList[selectedPlayerIndex];

		MoveToSelectedCharacter(selectedPlayerIndex);
	}

	public void PreviousCharacter()
	{
		if (selectedPlayerIndex <= 0)
		{
			return;
		}
		selectedPlayerIndex--;

		currentPlayerSO.playerDetails = playerDetailsList[selectedPlayerIndex];

		MoveToSelectedCharacter(selectedPlayerIndex);
	}

	private void MoveToSelectedCharacter(int selectedPlayerIndex)
	{
		if (moveCoroutine != null)
		{
			StopCoroutine(moveCoroutine);
		}
		moveCoroutine = StartCoroutine(MoveToSelectedCharacterCoroutine(selectedPlayerIndex));
	}

	private IEnumerator MoveToSelectedCharacterCoroutine(int selectedPlayerIndex)
	{
		// 计算当前锚点的本地 X 位置和目标本地 X 位置
		float currentLocalXposition = characterSelectorAnchor.localPosition.x;
		float targetLocalXposition = selectedPlayerIndex * offset * characterSelectorAnchor.localScale.x * -1f;

		while(Mathf.Abs(currentLocalXposition - targetLocalXposition) > 0.01f)
		{
			currentLocalXposition = Mathf.Lerp(currentLocalXposition, targetLocalXposition, 10f * Time.deltaTime);

			characterSelectorAnchor.localPosition = new Vector3(currentLocalXposition, characterSelectorAnchor.localPosition.y, characterSelectorAnchor.localPosition.z);
			yield return null;
		}

		characterSelectorAnchor.localPosition = new Vector3(targetLocalXposition, characterSelectorAnchor.localPosition.y, characterSelectorAnchor.localPosition.z);
	}

	public void UpdatePlayerName()
	{
		currentPlayerSO.playerName = playerNameInput.text;
	}
}