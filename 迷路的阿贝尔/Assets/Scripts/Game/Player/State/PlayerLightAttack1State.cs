public class PlayerLightAttack1State : PlayerMeleeAttackState
{
    public PlayerLightAttack1State(FiniteStateMachine stateMachine, Player player, D_Player playerData) : base(stateMachine, player, playerData)
    {
        animationStateName = playerData.LightAttack1StateAnimationName;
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
            stateMachine.ChangeState(player.LightAttack2State);
        }
    }
}