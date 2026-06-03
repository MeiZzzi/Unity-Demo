using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1_MeleeAttackState : BossMeleeAttackState<Boss1>
{
    public B1_MeleeAttackState(FiniteStateMachine stateMachine, Boss1 enemy, D_EnemyMeleeAttackState stateData) : base(stateMachine, enemy, stateData)
    {

    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (isExitingState) return;

        if (isAnimationFinished)
        {
            enemy.CheckIfShouldFlip();
            if (!performCloseRangeAction)
            {
                stateMachine.ChangeState(enemy.moveState);
            }
            isAnimationFinished = false;
        }
    }
}