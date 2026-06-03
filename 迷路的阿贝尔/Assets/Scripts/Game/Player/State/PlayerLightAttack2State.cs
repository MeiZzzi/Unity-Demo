using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLightAttack2State : PlayerMeleeAttackState
{
    public PlayerLightAttack2State(FiniteStateMachine stateMachine, Player player, D_Player playerData) : base(stateMachine, player, playerData)
    {
        animationStateName = playerData.LightAttack2StateAnimationName;
    }
    public override void AnimationTrigger()
    {
        base.AnimationTrigger();

        player.TriggerAttack(playerData.lightAttackDamage);
    }
    public override void Enter()
    {
        base.Enter();

        player.SetVelocityX(player.FacingDirection * playerData.lightAttakMovementForce);
        player.SetPlayerAttackDamage(playerData.lightAttackDamage);
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (isExitingState) return;

        if (isCombo && isAnimationFinished)
        {
            stateMachine.ChangeState(player.LightAttack3State);
        }
    }
}
