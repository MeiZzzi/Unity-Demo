using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyDeadState<T> : EnemyState<T> where T : BaseEnemy
{
    protected D_EnemyDeadState stateData;

    protected EnemyDeadState(FiniteStateMachine stateMachine, T enemy, D_EnemyDeadState stateData) : base(stateMachine, enemy)
    {
        this.stateData = stateData;
        animationStateName = stateData.animationStateName;
    }

    public override void Enter()
    {
        base.Enter();

        enemy.SetVelocityX(0);
        enemy.SetVelocityY(0);

        Collider2D[] colliders = enemy.GetComponentsInChildren<Collider2D>();
        foreach (var collider in colliders)
        {
            collider.enabled = false;
        }

        enemy.RB.gravityScale = 0;
    }
    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();

        Dead();
    }

    public abstract void Dead();

}