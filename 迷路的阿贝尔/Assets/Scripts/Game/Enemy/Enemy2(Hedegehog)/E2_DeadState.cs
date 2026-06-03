using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E2_DeadState : CrawlingEnemyDeadState<Enemy2>
{
    public E2_DeadState(FiniteStateMachine stateMachine, Enemy2 enemy, D_EnemyDeadState stateData) : base(stateMachine, enemy, stateData)
    {

    }

    public override void Dead()
    {
        GameObject.Destroy(enemy.gameObject);
    }
}
