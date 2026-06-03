using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GroundEnemyDeadState<T> : EnemyDeadState<T> where T : GroundEnemy
{
    protected GroundEnemyDeadState(FiniteStateMachine stateMachine, T enemy, D_EnemyDeadState stateData) : base(stateMachine, enemy, stateData)
    {

    }

    public override void Enter()
    {
        base.Enter();

        enemy.HideSlider();
    }
}