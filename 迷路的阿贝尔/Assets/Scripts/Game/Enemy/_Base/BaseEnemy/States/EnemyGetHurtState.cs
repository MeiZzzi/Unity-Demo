using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyGetHurtState<T> : EnemyState<T> where T : BaseEnemy
{
    protected D_EnemyGetHurtState stateData;
    protected EnemyGetHurtState(FiniteStateMachine stateMachine, T enemy, D_EnemyGetHurtState stateData) : base(stateMachine, enemy)
    {
        this.stateData = stateData;
        animationStateName = stateData.animationStateName;
    }
}