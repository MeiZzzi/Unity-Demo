using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "PotionData", menuName = "Data/Item Data/Potion Data")]
public class D_Potion : ScriptableObject
{
    public string potionName;
    public Sprite potionSprite;
    public int price;
    [TextArea] public string Infomation;
}