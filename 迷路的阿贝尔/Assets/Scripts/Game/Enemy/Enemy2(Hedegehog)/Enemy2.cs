using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy2 : CrawlingEnemy
{
    public E2_MoveState MoveState { get; private set; }
    public E2_DeadState DeadState { get; private set; }

    [SerializeField]
    private D_EnemyMoveState moveStateData;
    [SerializeField]
    private D_EnemyDeadState deadStateData;

    public override void Start()
    {
        base.Start();

        MoveState = new E2_MoveState(StateMachine, this, moveStateData);
        DeadState = new E2_DeadState(StateMachine, this, deadStateData);
        StateMachine.Initialize(MoveState);

        OnDead.AddListener(() => StateMachine.ChangeState(DeadState));
    }
}