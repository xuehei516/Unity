using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlashEffect : MonoBehaviour
{
   public IEnumerator FlashRoutine(Shader flashShader, Color flashColor, float flashTime,
	   SpriteRenderer[] spriteRendererArray, Material normalMaterial)
	{
		Material flashMaterial = new Material(flashShader);

		flashMaterial.SetColor("_FlashColor", flashColor);

		Material[] originalMaterialArray = new Material[spriteRendererArray.Length];
		for (int i = 0; i < spriteRendererArray.Length; i++)
		{
			originalMaterialArray[i] = spriteRendererArray[i].material;
			spriteRendererArray[i].material = flashMaterial;
		}

		float elapsed = 0f;
		while (elapsed < flashTime)
		{
			elapsed += Time.deltaTime;
			float t = elapsed / flashTime;

			float amount = 0f;
			if (t < 0.25f)
			{
				// 阶段1：前 25% 的时间，用 Mathf.Lerp 直接让值从 0 飙升到 1
				// (t / 0.25f) 可以把 0~0.25 的进度重新映射为 0~1 的百分比
				amount = Mathf.Lerp(0f, 1f, t / 0.25f);
			}
			else
			{
				// 阶段2：后 75% 的时间，让值从 1 慢慢下降回 0
				// (t - 0.25f) / 0.75f 可以把 0.25~1.0的进度重新映射为 0~1 的百分比
				amount = Mathf.Lerp(1f, 0f, (t - 0.25f) / 0.75f);
			}

			flashMaterial.SetFloat("_FlashAmount", amount);
			yield return null;
		}
		flashMaterial.SetFloat("_FlashAmount", 0f);

		for (int i=0;i<spriteRendererArray.Length;i++)
		{
			spriteRendererArray[i].material = originalMaterialArray[i];
		}

	}
}
