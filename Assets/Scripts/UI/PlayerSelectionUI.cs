using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class PlayerSelectionUI : MonoBehaviour
{
	#region Tooltip
	[Tooltip("玩家手部精灵渲染器")]
	#endregion
	public SpriteRenderer playerHandSpriteRenderer;
	#region Tooltip
	[Tooltip("玩家手部无武器精灵渲染器")]
	#endregion
	public SpriteRenderer playerHandNoWeaponSpriteRenderer;
	#region Tooltip
	[Tooltip("玩家武器精灵渲染器")]
	#endregion
	public SpriteRenderer playerWeaponSpriteRenderer;
	#region Tooltip
	[Tooltip("玩家动画组件")]
	#endregion
	public Animator animator;

	#region Validation
#if UNITY_EDITOR
	private void OnValidate()
	{
		HelperUtilities.ValidateCheckNullValue(this, nameof(playerHandSpriteRenderer), playerHandSpriteRenderer);
		HelperUtilities.ValidateCheckNullValue(this, nameof(playerHandNoWeaponSpriteRenderer), playerHandNoWeaponSpriteRenderer);
		HelperUtilities.ValidateCheckNullValue(this, nameof(playerWeaponSpriteRenderer), playerWeaponSpriteRenderer);
		HelperUtilities.ValidateCheckNullValue(this, nameof(animator), animator);
	}
#endif
	#endregion
}
