using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spell : MonoBehaviour
{
    private float damage;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<IDamageable>().Damage(damage);
        }
    }

    public void SetDamage(float damage)
    {
        this.damage = damage;
    }

    public void AnimationFinish()
    {
        Destroy(gameObject.transform.parent.gameObject);
    }
}