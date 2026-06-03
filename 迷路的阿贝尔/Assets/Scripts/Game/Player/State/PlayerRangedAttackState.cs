using UnityEngine;

public class PlayerRangedAttackState : PlayerAttackState
{
    private Transform arrowPosition;
    public PlayerRangedAttackState(FiniteStateMachine stateMachine, Player player, D_Player playerData, Transform arrowPosition) : base(stateMachine, player, playerData)
    {
        this.arrowPosition = arrowPosition;
        animationStateName = playerData.RangedAttackStateAnimationName;
    }

    public override void AnimationTrigger()
    {
        base.AnimationTrigger();

        GameObject.Instantiate(playerData.arrow, arrowPosition.position, player.transform.rotation);
    }
}