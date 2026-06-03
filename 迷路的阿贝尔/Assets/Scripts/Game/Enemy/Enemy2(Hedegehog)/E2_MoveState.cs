using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E2_MoveState : CrawlingEnemyMoveState<Enemy2>
{
    public E2_MoveState(FiniteStateMachine stateMachine, Enemy2 enemy, D_EnemyMoveState stateData) : base(stateMachine, enemy, stateData)
    {

    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();

        if (isExitingState) return;

        if (!isDetectingLedge)
        {
            enemy.Flip();
        }
    }
}