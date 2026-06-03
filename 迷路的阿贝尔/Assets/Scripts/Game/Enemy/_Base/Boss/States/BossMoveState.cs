using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BossMoveState<T> : EnemyMoveState<T> where T : Boss
{
    protected bool isTouchingWall;
    protected bool isDetectingLedge;
    protected bool performCloseRangeAction;
    protected bool performLongRangeAction;

    public BossMoveState(FiniteStateMachine stateMachine, T enemy, D_EnemyMoveState stateData) : base(stateMachine, enemy, stateData)
    {

    }
    public override void DoChecks()
    {
        base.DoChecks();

        isDetectingLedge = enemy.CheckLedge();
        isTouchingWall = enemy.CheckIfTouchingWall();
        performCloseRangeAction = enemy.CheckIfPerformCloseRangeAciton();
        performLongRangeAction = enemy.CheckIfPerformLongRangeAciton();
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();

        enemy.SetVelocityX(enemy.FacingDirection * stateData.movementSpeed);
    }
}