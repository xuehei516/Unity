using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(MaterializeEffect))]
public class ChestItem : MonoBehaviour
{
	private SpriteRenderer spriteRenderer;
	private TextMeshPro textTMP;
	private MaterializeEffect materializeEffect;
	/// <summary>
	/// 是否已经被实体化
	/// </summary>
	[HideInInspector] public bool isItemMaterialized = false;

	private void Awake()
	{
		spriteRenderer = GetComponentInChildren<SpriteRenderer>();
		textTMP = GetComponentInChildren<TextMeshPro>();
		materializeEffect = GetComponent<MaterializeEffect>();
	}

	public void Initialize(Sprite sprite, string text, Vector3 spawnPositon, Color color)
	{
		spriteRenderer.sprite = sprite;
		transform.localPosition = spawnPositon;

		StartCoroutine(MaterializeItem(color, text));
	}

	private IEnumerator MaterializeItem(Color color, string text)
	{
		SpriteRenderer[] spriteRendererArray = new SpriteRenderer[] { spriteRenderer };

		yield return materializeEffect.MaterializeRoutine(GameResources.Instance.materializeShader, color, 1f, spriteRendererArray, GameResources.Instance.litMaterial);
	
		textTMP.text = text;
		isItemMaterialized = true;
	}
}
