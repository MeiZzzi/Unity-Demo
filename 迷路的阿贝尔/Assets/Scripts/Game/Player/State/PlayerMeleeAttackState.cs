using UnityEngine;
public class PlayerMeleeAttackState : PlayerAttackState
{
    private bool primaryAttackInput;
    private bool isEnterComboTiming;
    protected bool isCombo;
    public PlayerMeleeAttackState(FiniteStateMachine stateMachine, Player player, D_Player playerData) : base(stateMachine, player, playerData)
    {

    }
    public override void Enter()
    {
        base.Enter();

        player.InputHandler.PerformPrimaryAttack();
        isCombo = false;
        isEnterComboTiming = false;
        primaryAttackInput = false;
    }
    public override void LogicUpdate()
    {
        primaryAttackInput = player.InputHandler.AttackInputs[(int)CombatInputs.Primary];

        if (!isCombo && isEnterComboTiming && primaryAttackInput)
        {
            isCombo = true;
        }

        if (!isCombo && isAnimationFinished)
        {
            xInput = player.InputHandler.NormalInputX;
            if (xInput != 0)
            {
                stateMachine.ChangeState(player.MoveState);
            }
            else
            {
                stateMachine.ChangeState(player.IdleState);
            }
        }
    }

    public override void AnimationTrigger()
    {
        base.AnimationTrigger();

        isEnterComboTiming = true;
    }
}