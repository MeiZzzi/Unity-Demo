using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHeavyAttack1State : PlayerMeleeAttackState
{
    public PlayerHeavyAttack1State(FiniteStateMachine stateMachine, Player player, D_Player playerData) : base(stateMachine, player, playerData)
    {
        animationStateName = playerData.HeavyAttack1StateAnimationName;
    }
    public override void AnimationTrigger()
    {
        base.AnimationTrigger();

        player.TriggerAttack(playerData.heavyAttackDamage);
    }

    public override void Enter()
    {
        base.Enter();

        player.SetVelocityX(player.FacingDirection * playerData.heavyAttakMovementForce);
        player.SetPlayerAttackDamage(playerData.heavyAttackDamage);
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (isExitingState) return;

        if (isCombo && isAnimationFinished)
        {
            stateMachine.ChangeState(player.HeavyAttack2State);
        }
    }
}