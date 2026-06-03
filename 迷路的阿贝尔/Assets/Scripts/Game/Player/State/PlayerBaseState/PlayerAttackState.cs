using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttackState : PlayerState
{
    protected int xInput;
    public PlayerAttackState(FiniteStateMachine stateMachine, Player player, D_Player playerData) : base(stateMachine, player, playerData)
    {

    }

    public override void Enter()
    {
        base.Enter();

        player.SetVelocityX(0);
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        xInput = player.InputHandler.NormalInputX;

        if (isAnimationFinished)
        {
            if (xInput == 0)
            {
                stateMachine.ChangeState(player.IdleState);
            }
            else
            {
                stateMachine.ChangeState(player.MoveState);
            }
        }
    }
}