using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyMeleeAttackState<T> : EnemyState<T> where T : BaseEnemy
{
    protected D_EnemyMeleeAttackState stateData;
    protected EnemyMeleeAttackState(FiniteStateMachine stateMachine, T enemy,D_EnemyMeleeAttackState stateData) : base(stateMachine, enemy)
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