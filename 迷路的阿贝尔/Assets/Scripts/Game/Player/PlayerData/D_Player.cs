using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayData", menuName = "Data/Player Data")]
public class D_Player : ScriptableObject
{
    [Header("基本属性")]
    public float maxHealth = 100f;
    public float maxPower = 30f;
    public FacingDirection facingDirection = FacingDirection.Right;

    [Header("检测参数")]
    public float groundCheckRadius = 0.3f;
    public float wallCheckDistance = 3f;
    public LayerMask groundLayer;

    [Header("移动参数")]
    public float movementVelocity = 10f;

    [Header("跳跃参数")]
    public float jumpForce = 20f;
    public int amountOfJumps = 1;
    public float jumpCoyoteTime = 0.2f;
    public float fallMultiplier = 1.5f;
    public float jumpCutMultiplier = 2f;

    [Header("攻击参数")]
    public float lightAttackDamage = 10f;
    public float heavyAttackDamage = 20f;
    public float lightAttakMovementForce = 4f;
    public float heavyAttakMovementForce = 2.5f;

    public GameObject arrow;

    [Header("动画状态名")]
    public string IdleStateAnimationName = "Idle";
    public string MoveStateAnimationName = "Move";
    public string JumpStateAnimationName = "Jump";
    public string JumpToTopStateAnimationName = "JumpToTop";
    public string FallStateAnimationName = "Fall";
    public string LandStateAnimationName = "Land";
    public string RangedAttackStateAnimationName = "RangedAttack";
    public string LightAttack1StateAnimationName = "LightAttack1";
    public string LightAttack2StateAnimationName = "LightAttack2";
    public string LightAttack3StateAnimationName = "LightAttack3";
    public string HeavyAttack1StateAnimationName = "HeavyAttack1";
    public string HeavyAttack2StateAnimationName = "HeavyAttack2";
    public string HeavyAttack3StateAnimationName = "HeavyAttack3";

}