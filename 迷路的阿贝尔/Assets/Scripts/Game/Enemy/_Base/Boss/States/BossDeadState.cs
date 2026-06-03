using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BossDeadState<T> : EnemyDeadState<T> where T : Boss
{
    public BossDeadState(FiniteStateMachine stateMachine, T enemy, D_EnemyDeadState stateData) : base(stateMachine, enemy, stateData)
    {
    }
    public override void Enter()
    {
        base.Enter();

        enemy.RB.gravityScale = 0;
    }
}
