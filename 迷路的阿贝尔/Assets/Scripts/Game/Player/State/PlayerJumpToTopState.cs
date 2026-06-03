using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJumpToTopState : PlayerInAirState
{
    public PlayerJumpToTopState(FiniteStateMachine stateMachine, Player player, D_Player playerData) : base(stateMachine, player, playerData)
    {
        animationStateName = playerData.JumpToTopStateAnimationName;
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

        if (isExitingState) return;

        if (isAnimationFinished)
        {
            stateMachine.ChangeState(player.FallState);
        }
    }
}
