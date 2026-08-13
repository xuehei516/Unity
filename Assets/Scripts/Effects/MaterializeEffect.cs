using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MaterializeEffect : MonoBehaviour
{
    
    /// <param name="materializeShader">目标效果着色器</param>
    /// <param name="materializeColor">目标颜色</param>
    /// <param name="materializeTime">目标时间</param>
    /// <param name="spriteRendererArray">目标精灵渲染器数组</param>
    /// <param name="normalMaterial">目标普通材质</param>
    /// <returns></returns>
    public IEnumerator MaterializeRoutine(Shader materializeShader, Color materializeColor, float materializeTime,
        SpriteRenderer[] spriteRendererArray, Material normalMaterial)
    {
        Material materializeMaterial = new Material(materializeShader);

        materializeMaterial.SetColor("_EmissionColor", materializeColor);

        foreach(SpriteRenderer spriteRenderer in spriteRendererArray)
        {
            spriteRenderer.material = materializeMaterial;
        }

        float dissolveAmount = 0f;

        while (dissolveAmount < 1f)
        {
            dissolveAmount += Time.deltaTime / materializeTime;

            materializeMaterial.SetFloat("_DissolveAmount", dissolveAmount);

            yield return null;
        }

		foreach (SpriteRenderer spriteRenderer in spriteRendererArray)
		{
			spriteRenderer.material = normalMaterial;
		}
	}
}
