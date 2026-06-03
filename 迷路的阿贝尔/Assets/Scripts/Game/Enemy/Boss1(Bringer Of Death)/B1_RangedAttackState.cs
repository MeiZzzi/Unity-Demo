using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1_RangedAttackState : BossRangedAttackState<Boss1>
{
    protected int count;
    public B1_RangedAttackState(FiniteStateMachine stateMachine, Boss1 enemy, D_EnemyRangedAttackState stateData) : base(stateMachine, enemy, stateData)
    {

    }

    public override void Enter()
    {
        base.Enter();

        count = 0;
    }
    public override void AnimationTrigger()
    {
        base.AnimationTrigger();

        Object.Instantiate(stateData.product, enemy.GetCheckPlayer().position, Quaternion.identity).GetComponentInChildren<Spell>().SetDamage(stateData.attackDamgae);
    }

    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();

        if (isExitingState) return;

        count++;
        if (count >= stateData.attackCount)
        {
            lastAttackTime = Time.time;
            if (enemy.CheckIfPerformCloseRangeAciton())
            {
                stateMachine.ChangeState(enemy.meleeAttackState);
            }
            else
            {
                stateMachine.ChangeState(enemy.moveState);
            }
        }
    }
}