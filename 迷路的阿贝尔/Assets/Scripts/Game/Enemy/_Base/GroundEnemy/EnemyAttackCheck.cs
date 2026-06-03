using UnityEngine;

public class EnemyAttackCheck : MonoBehaviour
{
    public Vector3 offset;
    public float checkRadius;
    public LayerMask attackLayer;

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position + offset, checkRadius);
    }

    public void GetTargetOfAttack(out IDamageable target)
    {
        Collider2D collider = Physics2D.OverlapCircle(transform.position + offset, checkRadius, attackLayer);
        target = collider?.GetComponent<IDamageable>();
    }
}