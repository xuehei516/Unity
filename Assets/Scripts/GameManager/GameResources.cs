using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Tilemaps;

//作为游戏的全局资源管理器，懒汉写法，第一次访问时才加载资源
public class GameResources : MonoBehaviour
{
    private static GameResources instance;

    public static GameResources Instance
    {
        get
        {
            if (instance == null)
            {
				//它会去项目目录中所有名为 Resources 的文件夹下，寻找文件名为 GameResources 的预制体（Prefab）或资源资产，
                //并获取其上面挂载的 GameResources 组件
				instance = Resources.Load<GameResources>("GameResources");
			}
            return instance;
		}
    }

    #region Header
    [Space(10)]
    [Header("")]
	#endregion
	#region Tooltip
	[Tooltip("使用RoomNodeTypeListSO类型")]
	#endregion
	public RoomNodeTypeListSO roomNodeTypeList;

    [Space(10)]
    [Header("玩家")]
    [Tooltip("当前玩家的so，用于在scene间引用当前玩家")]
    public CurrentPlayerSO currentPlayer;
    [Tooltip("玩家详情列表")]
    public List<PlayerDetailsSO> playerDetailsList;

	[Space(10)]
	[Header("材质")]

	[Tooltip("暗淡的材质")]
	public Material dimmedMaterial;
    [Tooltip("默认材质")]
    public Material litMaterial;
    [Tooltip("变量光照着色器")]
    public Shader variableLitShader;
    [Tooltip("材质化着色器")]
	public Shader materializeShader;

    [Space(10)]
    [Header("UI")]

    [Tooltip("弹药图标预制体")]
	public GameObject ammoIconPrefab;
    [Tooltip("生命图标预制体")]
    public GameObject heartIconPrefab;

    [Space(10)]
    [Header("音乐")]
    [Tooltip("音乐主混音器组")]
    public AudioMixerGroup musicMasterMixerGroup;
    [Tooltip("音乐全开快照")]
    public AudioMixerSnapshot musicOnFullSnapshot;
    [Tooltip("音乐低音快照")]
    public AudioMixerSnapshot musicLowSnapshot;
    [Tooltip("音乐静音快照")]
    public AudioMixerSnapshot musicOffSnapshot;
    [Tooltip("主菜单音乐")]
    public MusicTrackSO mainMenuMusicSO;

	[Space(10)]
	[Header("音效")]

    [Tooltip("音效主混音器组")]
    public AudioMixerGroup soundMasterMixerGroup;
    [Tooltip("开关门音效")]
    public SoundEffectSO doorOpenCloseSoundEffectSO;
    [Tooltip("翻桌音效")]
    public SoundEffectSO tableFlipSoundEffectSO;
    [Tooltip("打开宝箱音效")]
    public SoundEffectSO chestOpenSoundEffectSO;
    [Tooltip("拾取生命值音效")]
    public SoundEffectSO healthPickUp;
    [Tooltip("拾取弹药音效")]
    public SoundEffectSO ammoPickUp;
    [Tooltip("拾取武器音效")]
	public SoundEffectSO weaponPickUp;

    [Space(10)]
	[Header("特殊瓦片")]
    [Tooltip("敌人不可通行的碰撞瓦片数组")]
	public TileBase[] enemyUnwalkableCollisionTilesArray;
    [Tooltip("敌人首选路径瓦片")]
	public TileBase preferredEnemyPathTile;

    [Space(10)]
    [Header("宝箱")]

    [Tooltip("宝箱物品预制体")]
	public GameObject chestItemPrefab;
    [Tooltip("生命图标")]
    public Sprite heartIcon;
    [Tooltip("弹药图标")]
	public Sprite ammoIcon;

    [Space(10)]
    [Header("小地图")]
    public GameObject minimapSkullPrefab;

#if UNITY_EDITOR
	private void OnValidate()
	{
		HelperUtilities.ValidateCheckNullValue(this, nameof(roomNodeTypeList), roomNodeTypeList);
        HelperUtilities.ValidateCheckNullValue(this, nameof(currentPlayer), currentPlayer);
        HelperUtilities.ValidateCheckNullValue(this, nameof(dimmedMaterial), dimmedMaterial);
        HelperUtilities.ValidateCheckNullValue(this, nameof(litMaterial), litMaterial);
        HelperUtilities.ValidateCheckNullValue(this, nameof(variableLitShader), variableLitShader);
        HelperUtilities.ValidateCheckNullValue(this, nameof(ammoIconPrefab), ammoIconPrefab);
    }
#endif
}
