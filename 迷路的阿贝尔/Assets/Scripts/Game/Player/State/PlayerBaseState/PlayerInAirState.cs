using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInAirState : PlayerState
{
    protected bool isTouchingWall;
    protected bool isTouchingGround;
    protected bool jumpInput;
    protected bool primaryAttack;
    protected int xInput;

    public bool CoyoteTiming { get; private set; }
    public float startCoyoteTime;
    public PlayerInAirState(FiniteStateMachine stateMachine, Player player, D_Player playerData) : base(stateMachine, player, playerData)
    {
        CoyoteTiming = false;
    }
    public override void Enter()
    {
        base.Enter();
    }
    public override void DoChecks()
    {
        base.DoChecks();

        isTouchingGround = player.CheckIfTouchingGround();
        isTouchingWall = player.CheckIfTouchingWall();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        xInput = player.InputHandler.NormalInputX;
        jumpInput = player.InputHandler.JumpInput;
        primaryAttack = player.InputHandler.AttackInputs[(int)CombatInputs.Primary];
        player.CheckIfShouldFlip(xInput);
        player.SetVelocityX(playerData.movementVelocity * xInput);

        if (CoyoteTiming)
        {
            if (Time.time >= startCoyoteTime + playerData.jumpCoyoteTime)
            {
                player.JumpState.DecreaseAmountOfJumpsLeft();
                CoyoteTiming = false;
            }
        }

        if (primaryAttack)
        {
            stateMachine.ChangeState(player.LightAttack1State);
        }
        else if (jumpInput && player.JumpState.CheckIfCanJump())
        {
            CoyoteTiming = false;
            stateMachine.ChangeState(player.JumpState);
        }
    }

    public void StartCoyoteTimer()
    {
        CoyoteTiming = true;
        startCoyoteTime = Time.time;
    }
}