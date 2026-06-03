using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Items", menuName = "ScriptableObjects/Data/Items")]
public class ItemsData_SO : ScriptableObject
{
    public List<ItemStaticData> itemDataList;
}