using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E1_MoveState : GroundEnemyMoveState<Enemy1>
{
    public E1_MoveState(FiniteStateMachine stateMachine, Enemy1 enemy,D_EnemyMoveState stateData) : base(stateMachine, enemy, stateData)
    {
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (performCloseRangeAction)
        {
            stateMachine.ChangeState(enemy.MeleeAttackState);
        }
        else if (isTouchingWall || !isDetectingLedge)
        {
            enemy.IdleState.SetFlipAfterIdle(true);
            stateMachine.ChangeState(enemy.IdleState);
        }
    }
}