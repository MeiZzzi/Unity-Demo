using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GroundEnemyIdleState<T> : EnemyIdleState<T> where T : GroundEnemy
{
    protected bool flipAfterIdle;
    protected bool isIdleTimeOver;
    protected bool isPlayerWhitinHateRange;
    protected bool performCloseRangeAction;

    protected float idleTime;

    protected GroundEnemyIdleState(FiniteStateMachine stateMachine, T enemy, D_EnemyIdleState stateData) : base(stateMachine, enemy, stateData)
    {
    }

    public override void DoChecks()
    {
        base.DoChecks();

        isPlayerWhitinHateRange = enemy.CheckPlayerWithinHateRange();
        performCloseRangeAction = enemy.CheckIfPerformCloseRangeAciton();
    }

    public override void Enter()
    {
        base.Enter();

        isIdleTimeOver = false;
        SetRandomIdleTime();
    }

    public override void Exit()
    {
        base.Exit();

        if (flipAfterIdle)
        {
            enemy.Flip();
            flipAfterIdle = false;
        }
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (Time.time >= enterTime + idleTime)
        {
            isIdleTimeOver = true;
        }
    }

    public void SetFlipAfterIdle(bool flip)
    {
        flipAfterIdle = flip;
    }

    private void SetRandomIdleTime()
    {
        idleTime = Random.Range(stateData.minIdleTime, stateData.maxIdleTime);
    }
}