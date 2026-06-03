using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "B_Data", menuName = "Data/Enemy/Base/Boss")]
public class D_Boss : D_BaseEnemy
{
    [Header("检测参数")]
    public float groundCheckRadius = 0.3f;
    public float ledgeCheckDistance = 0.3f;
    public float wallCheckDistance = 0.3f;
    public LayerMask groundLayer;
    public LayerMask playerLayer;

    [Header("其他参数")]
    public float closeRangeActionDistance = 1f;
    public float longRangeActionDistance = 3f;
}