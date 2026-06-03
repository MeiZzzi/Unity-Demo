using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : MonoBehaviour
{
    public D_Arrow data;
    private Rigidbody2D rb;
    private Collider2D arrowCollider;
    private float xStartPositon;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        arrowCollider = GetComponent<Collider2D>();
        rb.gravityScale = 0;
        xStartPositon = transform.position.x;
        rb.AddForce(transform.right * data.velocity, ForceMode2D.Impulse);
    }

    private void Update()
    {
        if (Mathf.Abs(xStartPositon - transform.position.x) >= data.flightDistance)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Destroy(gameObject);
            collision.GetComponent<Entity>().SendMessage("Damage", data.damageAmount);
        }
        else if (collision.CompareTag("Ground"))
        {
            rb.velocity = Vector2.zero;
            arrowCollider.enabled = false;
            Destroy(gameObject, 3.0f);
        }
    }
}