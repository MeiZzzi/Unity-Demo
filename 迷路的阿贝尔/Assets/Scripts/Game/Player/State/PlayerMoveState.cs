using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveState : PlayerTouchingGroundState
{
    public PlayerMoveState(FiniteStateMachine stateMachine, Player player, D_Player playerData) : base(stateMachine, player, playerData)
    {
        animationStateName = playerData.MoveStateAnimationName;
    }
    public override void Enter()
    {
        base.Enter();

    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (isExitingState) return;

        player.CheckIfShouldFlip(xInput);
        player.SetVelocityX(xInput * playerData.movementVelocity);

        if (xInput == 0)
        {
            stateMachine.ChangeState(player.IdleState);
        }
    }

}