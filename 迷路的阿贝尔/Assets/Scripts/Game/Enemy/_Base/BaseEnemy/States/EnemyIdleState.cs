using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyIdleState<T> : EnemyState<T> where T : BaseEnemy
{
    protected D_EnemyIdleState stateData;
    protected EnemyIdleState(FiniteStateMachine stateMachine, T enemy, D_EnemyIdleState stateData) : base(stateMachine, enemy)
    {
        this.stateData = stateData;
        animationStateName = stateData.animationStateName;
    }

    public override void Enter()
    {
        base.Enter();

        enemy.SetVelocityX(0);
        enemy.SetVelocityY(0);
    }
}