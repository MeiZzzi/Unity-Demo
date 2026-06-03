using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrawlingEnemyAttack : MonoBehaviour
{
    public float damage = 10f;
    public float attackIntervalTime = 0.5f;
    private float lastAttackTime;
    private bool canAttack=true;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (canAttack)
            {
                collision.GetComponent<IDamageable>().Damage(damage);
                lastAttackTime = Time.time;
                canAttack = false;
                StartCoroutine(CheckAttack());
            }
        }
    }

    IEnumerator CheckAttack()
    {
        while (lastAttackTime + attackIntervalTime > Time.time)
        {
            yield return null;
        }
        canAttack = true;
    }
}