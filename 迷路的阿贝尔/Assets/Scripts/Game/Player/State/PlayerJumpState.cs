using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJumpState : PlayerInAirState
{
    private int amountOfJumpsLeft;
    private bool isJumpCut;
    public PlayerJumpState(FiniteStateMachine stateMachine, Player player, D_Player playerData) : base(stateMachine, player, playerData)
    {
        amountOfJumpsLeft = playerData.amountOfJumps;
        animationStateName = playerData.JumpStateAnimationName;
    }

    public override void Enter()
    {
        base.Enter();

        player.InputHandler.PerformJump();
        isJumpCut = false;
        player.RB.AddForce(playerData.jumpForce * Vector2.up, ForceMode2D.Impulse);
        amountOfJumpsLeft--;
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (isExitingState) return;

        if (!isJumpCut && player.InputHandler.JumpCut)
        {
            isJumpCut = true;
        }
        if (isJumpCut)
        {
            player.RB.velocity += Vector2.up * Physics2D.gravity.y * playerData.jumpCutMultiplier * Time.deltaTime;
        }

        if (player.CurrentVelocity.y <= 0.01f)
        {
            if (isJumpCut)
            {
                stateMachine.ChangeState(player.FallState);
            }
            else
            {
                stateMachine.ChangeState(player.JumpToTopState);
            }
        }
    }

    public bool CheckIfCanJump()
    {
        return amountOfJumpsLeft > 0;
    }

    public void ResetAmountOfJumpsLeft()
    {
        amountOfJumpsLeft = playerData.amountOfJumps;
    }

    public void DecreaseAmountOfJumpsLeft()
    {
        amountOfJumpsLeft--;
    }
}