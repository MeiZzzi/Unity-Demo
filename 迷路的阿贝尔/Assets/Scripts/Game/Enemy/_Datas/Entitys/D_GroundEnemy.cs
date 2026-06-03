using UnityEngine;

[CreateAssetMenu(fileName = "E_Data", menuName = "Data/Enemy/Base/Ground Enemy")]
public class D_GroundEnemy : D_BaseEnemy
{
    [Header("检测参数")]
    public float groundCheckRadius = 0.3f;
    public float wallCheckDistance = 0.3f;
    public float ledgeCheckDistance = 0.3f;
    public LayerMask groundLayer;
    public LayerMask playerLayer;

    [Header("仇恨范围")]
    public float widthHateRange = 3f;
    public float heightHateRange = 4f;

    [Header("其他参数")]
    public float closeRangeActionDistance = 1f;
}