using UnityEngine;

//该特性允许在Unity编辑器中序列化该类，使其可以在Inspector面板中显示和编辑
[System.Serializable]
public class Doorway 
{
    // 门道中心所在瓦片位置（本地坐标）
    public Vector2Int position;
    // 门道的朝向（东南西北）
    public Orientation orientation;
    // 门的预制体
    public GameObject doorPrefab;

    #region Header
    [Header("开始复制的左上角位置")]
    #endregion
    public Vector2Int doorwayStartCopyPosition;

    #region Header
    [Header("要复制的门道瓦片宽度")]
    #endregion
    public int doorwayCopyTileWidth;

    #region Header
    [Header("要复制的门道瓦片高度")]
    #endregion
    public int doorwayCopyTileHeight;

    // 该门道是否已与另一个门道连接
    [HideInInspector]
    public bool isConnected = false;

    // 该门道是否不可用（例如已被封死或不可通行）
    [HideInInspector]
    public bool isUnavailable = false;
}
