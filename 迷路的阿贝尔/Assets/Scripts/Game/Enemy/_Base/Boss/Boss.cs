using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Boss : BaseEnemy
{
    public D_Boss enemyData;
    [SerializeField]
    protected Transform groundCheck;
    [SerializeField]
    protected Transform wallCheck;
    [SerializeField]
    protected Transform ledgeCheck;
    [SerializeField]
    protected BossCheckPlayer bossCheckPlayer;
    private Transform checkPlayer;
    public override void Start()
    {
        base.BaseEnemyData = enemyData;
        base.Start();

    }
    public override void Update()
    {
        base.Update();

        checkPlayer = bossCheckPlayer.GetCheckedPlayer();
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
        if (checkPlayer == null) return false;
        return Vector3.Distance(checkPlayer.transform.position, transform.position) < enemyData.closeRangeActionDistance;
    }
    public virtual bool CheckIfPerformLongRangeAciton()
    {
        if (checkPlayer == null) return false;
        return Vector3.Distance(checkPlayer.transform.position, transform.position) > enemyData.longRangeActionDistance;
    }
    public virtual void CheckIfShouldFlip()
    {
        if (checkPlayer == null) return;
        if (checkPlayer.position.x > transform.position.x && FacingDirection != (int)global::FacingDirection.Right)
        {
            Flip();
        }
        else if (checkPlayer.position.x < transform.position.x && FacingDirection != (int)global::FacingDirection.Left)
        {
            Flip();
        }
    }
    public virtual Transform GetCheckPlayer()
    {
        return checkPlayer;
    }
    public override void Flip()
    {
        FacingDirection *= -1;
        transform.Rotate(0, 180, 0);
    }
    public void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(groundCheck.position, enemyData.groundCheckRadius);
        Gizmos.DrawLine(wallCheck.position, new Vector2(wallCheck.position.x + FacingDirection * enemyData.wallCheckDistance, wallCheck.position.y));
        Gizmos.DrawLine(ledgeCheck.position, new Vector2(ledgeCheck.position.x, ledgeCheck.position.y - enemyData.ledgeCheckDistance));
        Gizmos.DrawWireSphere(transform.position, enemyData.closeRangeActionDistance);
    }
}