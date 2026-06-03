using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ArrowData", menuName = "Data/Weapon Data/Arrow Data")]
public class D_Arrow : ScriptableObject
{
    public float velocity = 20f;
    public float damageAmount = 10f;
    public float flightDistance = 10f;
}