using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class D_BaseEnemy : ScriptableObject
{
    [Header("»ù±¾ÊôÐÔ")]
    public float maxHealth = 30f;
    public FacingDirection facingDirection = FacingDirection.Right;
}