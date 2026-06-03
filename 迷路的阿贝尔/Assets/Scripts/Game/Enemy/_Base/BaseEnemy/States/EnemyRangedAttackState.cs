using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyRangedAttackState<T> : EnemyState<T> where T : BaseEnemy
{
    protected D_EnemyRangedAttackState stateData;
    protected EnemyRangedAttackState(FiniteStateMachine stateMachine, T enemy, D_EnemyRangedAttackState stateData) : base(stateMachine, enemy)
    {
        this.stateData = stateData;
        animationStateName = stateData.animationStateName;
    }

    public override void Enter()
    {
        base.Enter();

        enemy.SetVelocityX(0);
    }
}