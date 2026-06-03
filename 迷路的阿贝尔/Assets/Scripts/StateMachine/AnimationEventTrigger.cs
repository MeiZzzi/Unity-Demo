using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationEventTrigger : MonoBehaviour
{
    private State currentState;
    private Entity entity;

    private void Start()
    {
        entity = GetComponentInParent<Entity>();
    }

    public void AnimationTrigger()
    {
        currentState = entity.StateMachine.CurrentState;
        currentState.AnimationTrigger();
    }

    public void AnimationFinishTrigger()
    {
        currentState = entity.StateMachine.CurrentState;
        currentState.AnimationFinishTrigger();
    }
}