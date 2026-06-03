using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E1_DeadState : GroundEnemyDeadState<Enemy1>
{
    public E1_DeadState(FiniteStateMachine stateMachine, Enemy1 enemy, D_EnemyDeadState stateData) : base(stateMachine, enemy, stateData)
    {

    }

    public override void Dead()
    {
        GameObject.Destroy(enemy.gameObject);
    }
}