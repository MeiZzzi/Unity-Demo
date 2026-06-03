using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryData
{
    private Dictionary<ItemType,List<Item>> data;

    public InventoryData()
    {
        data = new();
    }
    public void AddItem(ItemStaticData itemStaticData, ItemDynamicData itemDynamicData)
    {
        if (data.TryGetValue(itemStaticData.type, out List<Item> itemList))
        {
            foreach (var item in itemList)
            {
                if (item.StaticData.Equals(itemStaticData))
                {
                    item.IncreaseHeldNum(itemDynamicData.number);
                    return;
                }
            }
            itemList.Add(new Item(itemStaticData, itemDynamicData));
        }
        else
        {
            itemList = new List<Item>() { new Item(itemStaticData, itemDynamicData) };
            data.Add(itemStaticData.type, itemList);
        }
    }
    public bool Contains(ItemStaticData itemStaticData)
    {
        if (!data.ContainsKey(itemStaticData.type))
        {
            return false;
        }
        foreach (var item in data[itemStaticData.type])
        {
            if (item.StaticData.Equals(itemStaticData))
            {
                return true;
            }
        }
        return false;
    }
    public List<Item> GetItemList(ItemType itemType)
    {
        return data[itemType];
    }
}