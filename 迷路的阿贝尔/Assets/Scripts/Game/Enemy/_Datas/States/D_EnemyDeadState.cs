using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DeadStateData", menuName = "Data/Enemy/State/Dead")]
public class D_EnemyDeadState : D_EnemyState
{
    public GameObject product;
    public float destoryTime;
}