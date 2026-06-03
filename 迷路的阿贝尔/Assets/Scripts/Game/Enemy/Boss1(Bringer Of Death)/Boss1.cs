using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss1 : Boss
{
    public B1_MoveState moveState { get; private set; }
    public B1_DeadState deadState { get; private set; }
    public B1_MeleeAttackState meleeAttackState { get; private set; }
    public B1_RangedAttackState rangedAttackState { get; private set; }

    [SerializeField]
    private D_EnemyMoveState moveStateData;
    [SerializeField]
    private D_EnemyMeleeAttackState meleeAttackStateData;
    [SerializeField]
    private D_EnemyRangedAttackState rangedAttackStateData;
    [SerializeField]
    private D_EnemyDeadState deadStateData;

    public override void Start()
    {
        base.Start();

        moveState = new B1_MoveState(StateMachine, this, moveStateData);
        deadState = new B1_DeadState(StateMachine, this, deadStateData);
        meleeAttackState = new B1_MeleeAttackState(StateMachine, this, meleeAttackStateData);
        rangedAttackState = new B1_RangedAttackState(StateMachine, this, rangedAttackStateData);

        StateMachine.Initialize(moveState);
        OnDead.AddListener(() => StateMachine.ChangeState(deadState));
    }
}