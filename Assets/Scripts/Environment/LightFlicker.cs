using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightFlicker : MonoBehaviour
{
    private Light2D light2D;
	[Tooltip("最小灯光强度")]
    [SerializeField] private float lightIntensityMin = 0.3f;
	[Tooltip("最大灯光强度")]
	[SerializeField] private float lightIntensityMax = 0.6f;
	[Tooltip("最小灯光闪烁间隔")]
    [SerializeField] private float lightFlickerTimeMin = 0.15f;
	[Tooltip("最大灯光闪烁间隔")]
    [SerializeField] private float lightFlickerTimeMax = 0.35f;

    private float lightFlickerTimer;

	private void Awake()
	{
        light2D = GetComponent<Light2D>();
	}

	private void Start()
	{
		ResetlightFlickerTimer();
	}

	private void Update()
	{
		if (light2D == null)
			return;

		lightFlickerTimer -= Time.deltaTime;

		if (lightFlickerTimer < 0f)
		{
			ResetlightFlickerTimer();

			SetlightIntensity();
		}
	}

	/// <summary>
	/// 重置灯光闪烁定时器
	/// </summary>
	private void ResetlightFlickerTimer()
	{
		lightFlickerTimer = Random.Range(lightFlickerTimeMin, lightFlickerTimeMax);
	}

	/// <summary>
	/// 设置灯光闪烁强度
	/// </summary>
	private void SetlightIntensity()
	{
		light2D.intensity = Random.Range(lightIntensityMin, lightIntensityMax);
	}
}
