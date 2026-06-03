using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class State
{
    protected FiniteStateMachine stateMachine;
    private Entity entity;
    protected float enterTime { get; private set; }

    protected string animationStateName;
    protected bool isAnimationFinished;
    protected bool isExitingState;
    protected State(FiniteStateMachine stateMachine, Entity entity)
    {
        this.stateMachine = stateMachine;
        this.entity = entity;
    }

    public virtual void Enter()
    {
        enterTime = Time.time;
        entity.Anim.Play(animationStateName);
        isExitingState = false;
        isAnimationFinished = false;

        DoChecks();
    }
    public virtual void Exit()
    {
        isExitingState = true;
    }

    public virtual void LogicUpdate()
    {

    }
    public virtual void PhysicsUpdate()
    {
        DoChecks();
    }

    public virtual void DoChecks()
    {

    }
    public virtual void AnimationTrigger()
    {

    }

    public virtual void AnimationFinishTrigger()
    {
        isAnimationFinished = true;
    }
}