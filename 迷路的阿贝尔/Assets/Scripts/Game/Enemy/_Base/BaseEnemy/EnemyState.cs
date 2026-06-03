using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyState<T> : State where T : BaseEnemy
{
    protected T enemy;
    protected EnemyState(FiniteStateMachine stateMachine, T enemy) : base(stateMachine, enemy)
    {
        this.enemy = enemy;
    }
}