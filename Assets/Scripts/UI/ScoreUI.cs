using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    private TextMeshProUGUI scoreTextUI;

	private void Awake()
	{
		scoreTextUI = GetComponentInChildren<TextMeshProUGUI>();
	}

	private void OnEnable()
	{
		StaticEventHandler.OnScoreChanged += StaticEventHandler_OnScoreChanged;
	}

	private void OnDisable()
	{
		StaticEventHandler.OnScoreChanged -= StaticEventHandler_OnScoreChanged;
	}

	private void StaticEventHandler_OnScoreChanged(ScoreChangedEventArgs scoreChangedEventArgs)
	{
		scoreTextUI.text =$"SCORE: {scoreChangedEventArgs.score.ToString("###,###0")} \nMULTIPLIER: x{scoreChangedEventArgs.multiplier}";
	}
}
