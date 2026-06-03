using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E1_IdleState : GroundEnemyIdleState<Enemy1>
{
    public E1_IdleState(FiniteStateMachine stateMachine, Enemy1 enemy, D_EnemyIdleState stateData) : base(stateMachine, enemy, stateData)
    {
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (isPlayerWhitinHateRange)
        {
            if (enemy.IsPlayerOnTheRight != (enemy.FacingDirection == (int)FacingDirection.Right))
            {
                if (!flipAfterIdle) enemy.Flip();
            }
            if (performCloseRangeAction)
            {
                stateMachine.ChangeState(enemy.MeleeAttackState);
            }
            else
            {
                stateMachine.ChangeState(enemy.MoveState);
            }
        }
        else if (isIdleTimeOver)
        {
            stateMachine.ChangeState(enemy.MoveState);
        }
    }
}