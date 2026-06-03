using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IdleStateData", menuName = "Data/Enemy/State/Idle")]
public class D_EnemyIdleState : D_EnemyState
{
    public float minIdleTime = 1f;
    public float maxIdleTime = 2f;
}
