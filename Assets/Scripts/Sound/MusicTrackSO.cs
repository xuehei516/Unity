using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MusicTrack_", menuName = "Scriptable Objects/Sounds/MusicTrack")]
public class MusicTrackSO : ScriptableObject
{
    [Space(10)]
    [Header("音轨详情")]

    [Tooltip("音乐名称")]
	public string musicName;

    [Tooltip("要播放的音乐")]
    public AudioClip musicClip;

    [Tooltip("音乐音量")]
    [Range(0,1)] public float musicVolume;

	#region Validation
#if UNITY_EDITOR
	private void OnValidate()
	{
		HelperUtilities.ValidateCheckEmptyString(this, nameof(musicName), musicName);
		HelperUtilities.ValidateCheckNullValue(this, nameof(musicClip), musicClip);
		HelperUtilities.ValidateCheckPositiveValue(this, nameof(musicVolume), musicVolume, true);
	}
#endif
	#endregion

}
