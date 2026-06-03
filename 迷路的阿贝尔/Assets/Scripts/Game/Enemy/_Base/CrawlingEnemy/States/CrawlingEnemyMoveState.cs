using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class CrawlingEnemyMoveState<T> : EnemyMoveState<T> where T : CrawlingEnemy
{
    protected bool isDetectingLedge;
    protected CrawlingEnemyMoveState(FiniteStateMachine stateMachine, T enemy, D_EnemyMoveState stateData) : base(stateMachine, enemy, stateData)
    {

    }

    public override void DoChecks()
    {
        base.DoChecks();

        isDetectingLedge = enemy.CheckLedge();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        enemy.SetVelocityX(enemy.FacingDirection * stateData.movementSpeed);
    }
}