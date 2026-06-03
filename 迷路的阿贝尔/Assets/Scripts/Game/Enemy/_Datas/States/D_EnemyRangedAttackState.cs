using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RangedAttackStateData", menuName = "Data/Enemy/State/Ranged Attack")]
public class D_EnemyRangedAttackState : D_EnemyState
{
    public float attackDamgae = 8f;
    public int attackCount = 3;
    public float attackIntervalTime = 5f;
    public GameObject product;
}