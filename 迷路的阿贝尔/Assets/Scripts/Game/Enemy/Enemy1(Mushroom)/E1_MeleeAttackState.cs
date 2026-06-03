using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E1_MeleeAttackState : GroundEnemyMeleeAttackState<Enemy1>
{
    public E1_MeleeAttackState(FiniteStateMachine stateMachine, Enemy1 enemy,D_EnemyMeleeAttackState stateData) : base(stateMachine, enemy, stateData)
    {
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (isAnimationFinished && !performCloseRangeAction)
        {
            stateMachine.ChangeState(enemy.MoveState);
        }
    }
}