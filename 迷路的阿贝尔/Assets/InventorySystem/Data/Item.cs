using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Item 
{
    private ItemStaticData staticData;
    private ItemDynamicData dynamicData;

    public ItemStaticData StaticData => staticData;
    public ItemDynamicData DynamicData => dynamicData;

    public Item(ItemStaticData staticData, ItemDynamicData dynamicData)
    {
        this.staticData = staticData;
        this.dynamicData = dynamicData;
    }
    public void IncreaseHeldNum(int amount)
    {
        dynamicData.number += amount;
    }
    public void DecreaseHeldNum(int amount)
    {
        dynamicData.number -= amount;
    }
}
[System.Serializable]
public struct ItemStaticData
{
    public string id;
    public string name;
    public Sprite sprite;
    public ItemType type;
    [TextArea]
    public string description;
    [TextArea]
    public string detailedDescription;
}
[System.Serializable]
public struct ItemDynamicData
{
    public int number;
}