using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1_MoveState : BossMoveState<Boss1>
{
    public B1_MoveState(FiniteStateMachine stateMachine, Boss1 enemy, D_EnemyMoveState stateData) : base(stateMachine, enemy, stateData)
    {

    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (isExitingState) return;

        if (isTouchingWall || !isDetectingLedge)
        {
            enemy.Flip();
        }
        else if (performCloseRangeAction)
        {
            stateMachine.ChangeState(enemy.meleeAttackState);
        }
        else if (performLongRangeAction && enemy.rangedAttackState.CheckCanAttack())
        {
            stateMachine.ChangeState(enemy.rangedAttackState);
        }

        enemy.CheckIfShouldFlip();
    }
}