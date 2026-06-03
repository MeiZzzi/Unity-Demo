using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BossRangedAttackState<T> : EnemyRangedAttackState<T> where T : Boss
{
    private float intervalTime = 5f;
    protected float lastAttackTime;
    protected BossRangedAttackState(FiniteStateMachine stateMachine, T enemy, D_EnemyRangedAttackState stateData) : base(stateMachine, enemy, stateData)
    {
        intervalTime = stateData.attackIntervalTime;
    }
    public override void Enter()
    {
        base.Enter();
    }
    public bool CheckCanAttack()
    {
        return lastAttackTime + intervalTime < Time.time;
    }
}