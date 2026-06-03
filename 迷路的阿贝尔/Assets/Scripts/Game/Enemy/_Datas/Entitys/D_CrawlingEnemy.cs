using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "E_Data", menuName = "Data/Enemy/Base/Crawling Enemy")]
public class D_CrawlingEnemy : D_BaseEnemy
{
    [Header("¼ì²â²ÎÊý")]
    public float groundCheckRadius = 0.3f;
    public float ledgeCheckRadius = 0.3f;
    public LayerMask groundLayer;

    [Header("ÉËº¦")]
    public float damage = 10f;

}