using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : Entity, IDamageable
{
    #region State Info
    public D_Player playerData;
    public PlayerInputHandler InputHandler { get; private set; }
    public PlayerIdleState IdleState { get; private set; }
    public PlayerMoveState MoveState { get; private set; }
    public PlayerJumpState JumpState { get; private set; }
    public PlayerJumpToTopState JumpToTopState { get; private set; }
    public PlayerLandState LandState { get; private set; }
    public PlayerFallState FallState { get; private set; }
    public PlayerLightAttack1State LightAttack1State { get; private set; }
    public PlayerLightAttack2State LightAttack2State { get; private set; }
    public PlayerLightAttack3State LightAttack3State { get; private set; }
    public PlayerHeavyAttack1State HeavyAttack1State { get; private set; }
    public PlayerHeavyAttack2State HeavyAttack2State { get; private set; }
    public PlayerHeavyAttack3State HeavyAttack3State { get; private set; }
    public PlayerRangedAttackState RangedAttackState { get; private set; }
    #endregion
    public Vector2 CurrentVelocity { get; private set; }
    public float CurrentHealth { get; private set; }
    public float CurrentPower { get; private set; }

    public float CurrentAttackDamage { get; private set; }

    [SerializeField]
    protected Transform groundCheck;
    [SerializeField]
    protected Transform wallCheck;
    [SerializeField]
    private Transform arrowPosition;
    [SerializeField]
    private PlayerAttack playerAttack;

    private Vector2 movementDirection;

    public override void Awake()
    {
        base.Awake();
        IdleState = new PlayerIdleState(StateMachine, this, playerData);
        MoveState = new PlayerMoveState(StateMachine, this, playerData);
        JumpState = new PlayerJumpState(StateMachine, this, playerData);
        JumpToTopState = new PlayerJumpToTopState(StateMachine, this, playerData);
        FallState = new PlayerFallState(StateMachine, this, playerData);
        LandState = new PlayerLandState(StateMachine, this, playerData);
        LightAttack1State = new PlayerLightAttack1State(StateMachine, this, playerData);
        LightAttack2State = new PlayerLightAttack2State(StateMachine, this, playerData);
        LightAttack3State = new PlayerLightAttack3State(StateMachine, this, playerData);
        HeavyAttack1State = new PlayerHeavyAttack1State(StateMachine, this, playerData);
        HeavyAttack2State = new PlayerHeavyAttack2State(StateMachine, this, playerData);
        HeavyAttack3State = new PlayerHeavyAttack3State(StateMachine, this, playerData);
        RangedAttackState = new PlayerRangedAttackState(StateMachine, this, playerData, arrowPosition);
    }

    public override void Start()
    {
        base.Start();

        InputHandler = GetComponent<PlayerInputHandler>();
        StateMachine.Initialize(IdleState);
        FacingDirection = (int)playerData.facingDirection;
        CurrentHealth = playerData.maxHealth;
        CurrentPower = playerData.maxPower;
        GameUIManager.Instance.GetPanel<PlayerInfoPanel>().InitPlayerInformation(CurrentHealth, CurrentPower);
    }

    public override void Update()
    {
        base.Update();

        CurrentVelocity = RB.velocity;
    }
    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    public void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(groundCheck.position, playerData.groundCheckRadius);
        Gizmos.DrawLine(wallCheck.position, (Vector2)wallCheck.position + new Vector2(playerData.wallCheckDistance * FacingDirection, 0));
    }
    public bool CheckIfTouchingGround()
    {
        return Physics2D.OverlapCircle(groundCheck.position, playerData.groundCheckRadius, playerData.groundLayer);
    }
    public bool CheckIfTouchingWall()
    {
        return Physics2D.Raycast(wallCheck.position, transform.right, playerData.wallCheckDistance, playerData.groundLayer);
    }
    public void CheckIfShouldFlip(int xInput)
    {
        if (xInput != 0 && xInput != FacingDirection)
        {
            Flip();
        }
    }
    public void TriggerAttack(float damage)
    {
        playerAttack.TriggerAttack(damage);
    }

    public void Damage(float amount)
    {
        CurrentHealth -= amount;
        GameUIManager.Instance.GetPanel<PlayerInfoPanel>().ChangeHealthValue(CurrentHealth);
    }
    public void SetPlayerAttackDamage(float amount)
    {
        CurrentAttackDamage = amount;
    }
    public void SetVelocityX(float velocity)
    {
        movementDirection.Set(velocity, RB.velocity.y);
        RB.velocity = movementDirection;
    }
    public void SetVelocityY(float velocity)
    {
        movementDirection.Set(RB.velocity.x, velocity);
        RB.velocity = movementDirection;
    }
}