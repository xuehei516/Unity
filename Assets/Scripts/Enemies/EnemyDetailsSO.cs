using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyDetails_", menuName ="Scriptable Objects/Enemy/EnemyDetails")]
public class EnemyDetailsSO : ScriptableObject
{
    [Space(10)]
    [Header("敌人详情")]

    [Tooltip("敌人名称")]
	public string enemyName;

    [Tooltip("敌人预制体")]
    public GameObject enemyPrefab;

    [Tooltip("敌人追击距离")]
    public float chaseDistance = 50f;

    [Space(10)]
    [Header("敌人出场效果")]

	[Tooltip("敌人标准材质")]
    public Material enemyStandardMaterial;

    [Tooltip("敌人材质化时间")]
    public float enemyMaterializeTime;

    [Tooltip("敌人材质化Shader")]
	public Shader enemyMaterializeShader;

    [ColorUsage(true, true)]
	[Tooltip("敌人材质化颜色")]
	public Color enemyMaterializeColor;

    [Space(10)]
    [Header("敌人武器详情")]

    [Tooltip("敌人武器详情")]
	public WeaponDetailsSO enemyWeaponDetailsSO;

    [Tooltip("敌人开火间隔最小值")]
	public float firingIntervalMin = 0.1f;

    [Tooltip("敌人开火间隔最大值")]
	public float firingIntervalMax = 0.5f;

    [Tooltip("敌人开火持续时间最小值")]
	public float firingDurationMin = 1f;

    [Tooltip("敌人开火持续时间最大值")]
	public float firingDurationMax = 2f;

    [Tooltip("是否需要看到目标")]
    public bool firingLineOfSightRequired;

    [Space(10)]
    [Header("敌人血量详情")]

    [Tooltip("敌人血量详情数组")]
    public EnemyHealthDetails[] enemyHealthDetailsArray;

    [Tooltip("敌人是否在受到攻击后免疫伤害")]
    public bool isImmuneAfterHit = false;

    [Tooltip("敌人受到攻击后免疫伤害的时间")]
    public float hitImmunityTime;

    [Tooltip("敌人是否显示血条")]
    public bool isHealthBarDisplay = false;
}
