using UnityEngine;

//该特性允许在Unity编辑器中序列化该类，使其可以在Inspector面板中显示和编辑
[System.Serializable]
public class Doorway 
{
    /// <summary>
    /// 门道中心所在瓦片位置（本地坐标）
    /// </summary>
    public Vector2Int position;
    /// <summary>
    /// 门道的朝向（东南西北）
    /// </summary>
    public Orientation orientation;
    /// <summary>
    /// 门的预制体
    /// </summary>
    public GameObject doorPrefab;

    #region Header
    [Header("开始复制的左上角位置")]
	[Tooltip("开始复制的左上角位置")]
	#endregion
	public Vector2Int doorwayStartCopyPosition;

    #region Header
    [Header("要复制的门道瓦片宽度")]
	[Tooltip("要复制的门道瓦片宽度")]
	#endregion
	public int doorwayCopyTileWidth;

    #region Header
    [Header("要复制的门道瓦片高度")]
	[Tooltip("要复制的门道瓦片高度")]
	#endregion
	public int doorwayCopyTileHeight;

	/// <summary>
	/// 该门道是否已与另一个门道连接
	/// </summary>
	[HideInInspector] public bool isConnected = false;

	/// <summary>
	/// 该门道是否不可用（例如已被封死或不可通行）
	/// </summary>
	[HideInInspector] public bool isUnavailable = false;
}
