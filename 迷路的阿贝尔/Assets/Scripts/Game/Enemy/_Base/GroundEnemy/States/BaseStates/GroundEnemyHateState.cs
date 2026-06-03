using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GroundEnemyHateState<T> : EnemyState<T> where T : GroundEnemy
{
    protected bool isPlayerWhitinHateRange;
    protected bool performCloseRangeAction;
    protected GroundEnemyHateState(FiniteStateMachine stateMachine, T enemy) : base(stateMachine, enemy)
    {

    }

    public override void DoChecks()
    {
        base.DoChecks();

        isPlayerWhitinHateRange = enemy.CheckPlayerWithinHateRange();
        performCloseRangeAction = enemy.CheckIfPerformCloseRangeAciton();
    }
}