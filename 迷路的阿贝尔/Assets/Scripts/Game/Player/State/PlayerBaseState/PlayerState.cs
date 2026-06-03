using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerState : State
{
    protected D_Player playerData;
    protected Player player;

    public PlayerState(FiniteStateMachine stateMachine, Player player, D_Player playerData) : base(stateMachine, player)
    {
        this.player = player;
        this.playerData = playerData;
    }
}