using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Entity : MonoBehaviour
{ 
    public FiniteStateMachine StateMachine { get; private set; }
    public Animator Anim { get; private set; }
    public Rigidbody2D RB { get; private set; }
    public int FacingDirection { get; protected set; } = 1;
    protected UnityEvent OnDead;
    protected UnityEvent OnGetHurt;

    public virtual void Awake()
    {
        StateMachine = new FiniteStateMachine();
    }

    public virtual void Start()
    {
        RB = GetComponent<Rigidbody2D>();
        Anim = transform.Find("Sprite").GetComponent<Animator>();
        OnDead = new UnityEvent();
        OnGetHurt = new UnityEvent();
    }

    public virtual void Update()
    {
        StateMachine.CurrentState.LogicUpdate();
    }

    public virtual void FixedUpdate()
    {
        StateMachine.CurrentState.PhysicsUpdate();
    }
    public virtual void Flip()
    {
        FacingDirection *= -1;
        transform.Rotate(0, 180, 0);
    }
}