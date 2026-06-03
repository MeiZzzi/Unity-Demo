using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class CrawlingEnemy : BaseEnemy, ICrawlingEnemy
{
    public D_CrawlingEnemy enemyData;
    [SerializeField]
    protected Transform groundCheck;
    [SerializeField]
    protected Transform ledgeCheck;

    public override void Start()
    {
        base.BaseEnemyData = enemyData;
        base.Start();
    }
    public virtual bool CheckIfTouchingGround()
    {
        return Physics2D.OverlapCircle(groundCheck.position, enemyData.groundCheckRadius, enemyData.groundLayer);
    }
    public virtual bool CheckLedge()
    {
        return Physics2D.OverlapCircle(ledgeCheck.position, enemyData.ledgeCheckRadius, enemyData.groundLayer);
    }

    public void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(groundCheck.position, enemyData.groundCheckRadius);
        Gizmos.DrawWireSphere(ledgeCheck.position, enemyData.ledgeCheckRadius);
    }
}