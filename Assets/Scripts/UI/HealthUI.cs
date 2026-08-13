using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class HealthUI : MonoBehaviour
{
	private List<GameObject> healthHeartsList = new List<GameObject>();

	private void OnEnable()
	{
		GameManager.Instance.GetPlayer().healthEvent.OnHealthChanged += HealthEvent_OnHealthChanged;
	}

	private void OnDisable()
	{
		GameManager.Instance.GetPlayer().healthEvent.OnHealthChanged -= HealthEvent_OnHealthChanged;
	}

	private void HealthEvent_OnHealthChanged(HealthEvent healthEvent, HealthEventArgs healthEventArgs)
	{
		SetHealthBar(healthEventArgs);
	}

	private void SetHealthBar(HealthEventArgs healthEventArgs)
	{
		ClearHealthBar();

		int healthHearts = Mathf.CeilToInt(healthEventArgs.healthPercent * 100 / 20f);

		for (int i = 0; i < healthHearts; i++)
		{
			GameObject heart = Instantiate(GameResources.Instance.heartIconPrefab, transform);
			heart.GetComponent<RectTransform>().anchoredPosition = new Vector2(i * Settings.uiHeartSpacing, 0f);
			
			healthHeartsList.Add(heart);
		}
	}

	/// <summary>
	/// 清空血量UI
	/// </summary>
	private void ClearHealthBar()
	{
		foreach (GameObject gameObject in healthHeartsList)
		{
			Destroy(gameObject);
		}

		healthHeartsList.Clear();
	}
}
