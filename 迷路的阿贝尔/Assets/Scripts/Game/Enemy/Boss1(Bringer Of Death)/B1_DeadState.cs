using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1_DeadState : BossDeadState<Boss1>
{
    public B1_DeadState(FiniteStateMachine stateMachine, Boss1 enemy, D_EnemyDeadState stateData) : base(stateMachine, enemy, stateData)
    {

    }

    public override void Dead()
    {
        Object.Destroy(enemy.gameObject);
    }
}