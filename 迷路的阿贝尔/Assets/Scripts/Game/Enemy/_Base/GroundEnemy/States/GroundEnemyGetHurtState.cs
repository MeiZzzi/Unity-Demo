using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GroundEnemyGetHurtState<T> : EnemyGetHurtState<T> where T : GroundEnemy
{
    protected Vector2 repulseDirection;
    protected GroundEnemyGetHurtState(FiniteStateMachine stateMachine, T enemy, D_EnemyGetHurtState stateData) : base(stateMachine, enemy, stateData)
    {
    }

    public override void Enter()
    {
        base.Enter();

        if (enemy.IsPlayerOnTheRight != (enemy.FacingDirection == (int)FacingDirection.Right))
        {
            enemy.Flip();
        }
        repulseDirection = stateData.repulseDirection;
        repulseDirection.x *= -enemy.FacingDirection;
        enemy.RB.AddForce(repulseDirection, ForceMode2D.Impulse);
    }
}