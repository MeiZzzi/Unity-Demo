using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossCheckPlayer : MonoBehaviour
{
    private Transform checkPlayer;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            checkPlayer = collision.transform;
        }
    }
    public Transform GetCheckedPlayer()
    {
        return checkPlayer;
    }
}