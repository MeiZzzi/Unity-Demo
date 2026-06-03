using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EventTrigger : MonoBehaviour
{
    public UnityEvent OnTrigger;
    public bool onlyTriggerOnce = true;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            OnTrigger?.Invoke();
            if (onlyTriggerOnce) Destroy(gameObject);
        }
    }
}