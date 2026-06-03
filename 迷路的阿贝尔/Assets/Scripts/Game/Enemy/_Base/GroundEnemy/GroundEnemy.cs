using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GroundEnemy : BaseEnemy, IGroundEnemy
{
    public D_GroundEnemy enemyData;
    [SerializeField]
    protected Transform groundCheck;
    [SerializeField]
    protected Transform wallCheck;
    [SerializeField]
    protected Transform ledgeCheck;
    [SerializeField]
    protected Transform playerCheck;
    [SerializeField]
    protected EnemyAttackCheck attackCheck;

    public IDamageable CheckedPlayer { get; private set; }
    public bool IsPlayerOnTheRight { get; private set; }

    public override void Start()
    {
        base.BaseEnemyData = enemyData;
        base.Start();
    }

    public virtual bool CheckIfTouchingGround()
    {
        return Physics2D.OverlapCircle(groundCheck.position, enemyData.groundCheckRadius, enemyData.groundLayer);
    }
    public virtual bool CheckIfTouchingWall()
    {
        return Physics2D.Raycast(wallCheck.position, transform.right * FacingDirection, enemyData.wallCheckDistance, enemyData.groundLayer);
    }
    public virtual bool CheckLedge()
    {
        return Physics2D.Raycast(ledgeCheck.position, Vector2.down, enemyData.ledgeCheckDistance, enemyData.groundLayer);
    }
    public virtual bool CheckIfPerformCloseRangeAciton()
    {
        return Physics2D.Raycast(playerCheck.position, transform.right * FacingDirection, enemyData.closeRangeActionDistance, enemyData.playerLayer);
    }
    public virtual bool CheckPlayerWithinHateRange()
    {
        Collider2D collider = Physics2D.OverlapArea((Vector2)transform.position - new Vector2(enemyData.widthHateRange, enemyData.heightHateRange),
                                     (Vector2)transform.position + new Vector2(enemyData.widthHateRange, enemyData.heightHateRange), enemyData.playerLayer);
        if (collider == null)
        {
            CheckedPlayer = null;
            return false;
        }
        else
        {
            if (collider.transform.position.x > transform.position.x)
            {
                IsPlayerOnTheRight = true;
            }
            else
            {
                IsPlayerOnTheRight = false;
            }
            CheckedPlayer = collider as IDamageable;
            return true;
        }
    }

    public virtual IDamageable GetTargetOfAttack()
    {
        IDamageable target = null;
        attackCheck.GetTargetOfAttack(out target);
        return target;
    }

    public void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(groundCheck.position, enemyData.groundCheckRadius);
        Gizmos.DrawLine(wallCheck.position, new Vector2(wallCheck.position.x + FacingDirection * enemyData.wallCheckDistance, wallCheck.position.y));
        Gizmos.DrawLine(ledgeCheck.position, new Vector2(ledgeCheck.position.x, ledgeCheck.position.y - enemyData.ledgeCheckDistance));
        Gizmos.DrawWireSphere(new Vector2(playerCheck.position.x + FacingDirection * enemyData.closeRangeActionDistance, playerCheck.position.y), 0.3f);
    }
}