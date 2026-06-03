using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E1_GetHurtState : GroundEnemyGetHurtState<Enemy1>
{ 
    public E1_GetHurtState(FiniteStateMachine stateMachine, Enemy1 enemy, D_EnemyGetHurtState stateData) : base(stateMachine, enemy, stateData)
    {
    }

    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();

        stateMachine.ChangeState(enemy.MoveState);
    }
}