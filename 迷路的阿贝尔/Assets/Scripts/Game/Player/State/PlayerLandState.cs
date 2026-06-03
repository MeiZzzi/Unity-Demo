using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLandState : PlayerTouchingGroundState
{
    public PlayerLandState(FiniteStateMachine stateMachine, Player player, D_Player playerData) : base(stateMachine, player, playerData)
    {
        animationStateName = playerData.LandStateAnimationName;
    }

    public override void Enter()
    {
        base.Enter();

        player.SetVelocityX(0);
        player.SetVelocityY(0);
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (isExitingState) return;

        if (xInput != 0)
        {
            stateMachine.ChangeState(player.MoveState);
        }
        else if (isAnimationFinished)
        {
            stateMachine.ChangeState(player.IdleState);
        }
    }
}