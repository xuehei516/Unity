using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private GameObject healthBar;

	private HealthEvent healthEvent;

	private void Awake()
	{
		healthEvent = GetComponentInParent<HealthEvent>();
	}

	private void OnEnable()
	{
		healthEvent.OnHealthChanged += HealthEvent_OnHealthChanged;
	}

	private void OnDisable()
	{
		healthEvent.OnHealthChanged -= HealthEvent_OnHealthChanged;
	}

	private void HealthEvent_OnHealthChanged(HealthEvent healthEvent, HealthEventArgs healthEventArgs)
	{
		SetHealthBarValue(healthEventArgs.healthPercent);
	}

	private void SetHealthBarValue(float healthPercent)
    {
        healthBar.transform.localScale = new Vector3(healthPercent, 1f, 1f);
	}

	public void EnableHealthBar()
	{
		gameObject.SetActive(true);
	}

	public void DisableHealthBar()
	{
		gameObject.SetActive(false);
	}
}
