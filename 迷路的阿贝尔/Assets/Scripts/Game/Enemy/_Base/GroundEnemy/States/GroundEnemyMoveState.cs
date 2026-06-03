using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GroundEnemyMoveState<T> : EnemyMoveState<T> where T : GroundEnemy
{
    protected bool isTouchingWall;
    protected bool isDetectingLedge;
    protected bool isPlayerWhitinHateRange;
    protected bool performCloseRangeAction;
    protected GroundEnemyMoveState(FiniteStateMachine stateMachine, T enemy, D_EnemyMoveState stateData) : base(stateMachine, enemy, stateData)
    {
    }

    public override void DoChecks()
    {
        base.DoChecks();

        isDetectingLedge = enemy.CheckLedge();
        isTouchingWall = enemy.CheckIfTouchingWall();
        isPlayerWhitinHateRange = enemy.CheckPlayerWithinHateRange();
        performCloseRangeAction = enemy.CheckIfPerformCloseRangeAciton();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        enemy.SetVelocityX(enemy.FacingDirection * stateData.movementSpeed);

        if (isPlayerWhitinHateRange)
        {
            if (enemy.IsPlayerOnTheRight != (enemy.FacingDirection == (int)FacingDirection.Right))
            {
                enemy.Flip();
                enemy.SetVelocityX(enemy.FacingDirection * stateData.movementSpeed);
            }
        }
    }
}