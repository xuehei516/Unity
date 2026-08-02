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
}
