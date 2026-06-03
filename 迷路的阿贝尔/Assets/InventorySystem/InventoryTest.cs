using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryTest : SingletonMono<InventoryTest>
{
    public UIInventory uiInventory;
    void Start()
    {
        GetItem();
    }

   [ ContextMenu("获得物品")]
    void GetItem()
    {
        ItemDynamicData itemDynamicData = new ItemDynamicData();
        itemDynamicData.number = 1;
        foreach (var itemData in GameDataManager.Instance.itemsData.itemDataList)
        {
            InventoryManager.Instance.GetItem(itemData, itemDynamicData);
        }
    }
}