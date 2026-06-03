using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyMoveState<T> : EnemyState<T> where T : BaseEnemy
{
    protected D_EnemyMoveState stateData;
    protected EnemyMoveState(FiniteStateMachine stateMachine, T enemy, D_EnemyMoveState stateData) : base(stateMachine, enemy)
    {
        this.stateData = stateData;
        animationStateName = stateData.animationStateName;
    }
}