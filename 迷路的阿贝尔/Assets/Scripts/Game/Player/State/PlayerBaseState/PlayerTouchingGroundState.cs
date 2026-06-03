using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTouchingGroundState : PlayerState
{
    protected int xInput;
    protected bool isTouchingGround;
    protected bool pirmaryAttack;
    protected bool secondaryAttack;

    private bool jumpInput;
    public PlayerTouchingGroundState(FiniteStateMachine stateMachine, Player player, D_Player playerData) : base(stateMachine, player, playerData)
    {

    }

    public override void DoChecks()
    {
        base.DoChecks();

        isTouchingGround = player.CheckIfTouchingGround();
    }
    public override void Enter()
    {
        base.Enter();

        player.JumpState.ResetAmountOfJumpsLeft();
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();

        xInput = player.InputHandler.NormalInputX;
        jumpInput = player.InputHandler.JumpInput;
        pirmaryAttack = player.InputHandler.AttackInputs[(int)CombatInputs.Primary];
        secondaryAttack = player.InputHandler.AttackInputs[(int)CombatInputs.Secondary];

        if (pirmaryAttack)
        {
            stateMachine.ChangeState(player.LightAttack1State);
        }
        else if (secondaryAttack)
        {
            stateMachine.ChangeState(player.RangedAttackState);
        }
        else if (jumpInput && player.JumpState.CheckIfCanJump())
        {
            stateMachine.ChangeState(player.JumpState);
        }
        else if (!isTouchingGround)
        {
            player.FallState.StartCoyoteTimer();
            stateMachine.ChangeState(player.FallState);
        }
    }
}