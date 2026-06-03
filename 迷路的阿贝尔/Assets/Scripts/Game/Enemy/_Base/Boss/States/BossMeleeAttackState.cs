using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BossMeleeAttackState<T> : EnemyMeleeAttackState<T> where T : Boss
{
    protected bool performCloseRangeAction;
    public BossMeleeAttackState(FiniteStateMachine stateMachine, T enemy, D_EnemyMeleeAttackState stateData) : base(stateMachine, enemy, stateData)
    {

    }

    public override void DoChecks()
    {
        base.DoChecks();

        performCloseRangeAction = enemy.CheckIfPerformCloseRangeAciton();
    }
}