using UnityEngine;

public class Enemy1 : GroundEnemy
{
    public E1_IdleState IdleState { get; private set; }
    public E1_MoveState MoveState { get; private set; }
    public E1_MeleeAttackState MeleeAttackState { get; private set; }
    public E1_GetHurtState GetHurtState { get; private set; }
    public E1_DeadState DeadState { get; private set; }

    [SerializeField]
    private D_EnemyIdleState idleStateData;
    [SerializeField]
    private D_EnemyMoveState moveStateData;
    [SerializeField]
    private D_EnemyMeleeAttackState meleeAttackStateData;
    [SerializeField]
    private D_EnemyGetHurtState getHurtStateData;
    [SerializeField]
    private D_EnemyDeadState deadStateData;

    public override void Start()
    {
        base.Start();

        MoveState = new E1_MoveState(StateMachine, this, moveStateData);
        IdleState = new E1_IdleState(StateMachine, this, idleStateData);
        MeleeAttackState = new E1_MeleeAttackState(StateMachine, this, meleeAttackStateData);
        DeadState = new E1_DeadState(StateMachine, this, deadStateData);
        GetHurtState = new E1_GetHurtState(StateMachine, this, getHurtStateData);

        StateMachine.Initialize(IdleState);
        OnDead.AddListener(() => StateMachine.ChangeState(DeadState));
        OnGetHurt.AddListener(() => StateMachine.ChangeState(GetHurtState));
    }
}