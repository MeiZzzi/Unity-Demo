using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFallState : PlayerInAirState
{
    private bool jumpInput;
    public PlayerFallState(FiniteStateMachine stateMachine, Player player, D_Player playerData) : base(stateMachine, player, playerData)
    {
        animationStateName = playerData.FallStateAnimationName;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        player.RB.velocity += Vector2.up * Physics2D.gravity.y * playerData.fallMultiplier * Time.deltaTime;
        if (isTouchingGround)
        {
            jumpInput = player.InputHandler.JumpInput;
            if (jumpInput)
            {
                stateMachine.ChangeState(player.JumpState);
            }
            else if (xInput != 0)
            {
                stateMachine.ChangeState(player.MoveState);
            }
            else
            {
                stateMachine.ChangeState(player.LandState);
            }
        }
    }
}