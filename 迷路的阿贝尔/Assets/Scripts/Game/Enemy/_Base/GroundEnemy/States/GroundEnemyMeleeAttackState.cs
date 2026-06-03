using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GroundEnemyMeleeAttackState<T> : EnemyMeleeAttackState<T> where T : GroundEnemy
{
    private IDamageable targetOfAttack;
    protected bool performCloseRangeAction;

    protected GroundEnemyMeleeAttackState(FiniteStateMachine stateMachine, T enemy, D_EnemyMeleeAttackState stateData) : base(stateMachine, enemy, stateData)
    {
    }
    public override void DoChecks()
    {
        base.DoChecks();

        performCloseRangeAction = enemy.CheckIfPerformCloseRangeAciton();
    }
    public override void AnimationTrigger()
    {
        base.AnimationTrigger();
        targetOfAttack = enemy.GetTargetOfAttack();
        targetOfAttack?.Damage(stateData.attackDamage);
    }

}