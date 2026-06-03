using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : Singleton<InventoryManager>
{
    private InventoryData data;
    public InventoryData Data => data;

    private InventoryManager()
    {
        LoadData();
    }
    public void SaveData()
    {
        LocalConfig.SaveData(data);
    }
    public void LoadData()
    {
        data = LocalConfig.LoadData<InventoryData>();
        if (data == null)
        {
            data = new InventoryData();
        }
    }
    public void GetItem(ItemStaticData staticData,ItemDynamicData dynamicData)
    {
        data.AddItem(staticData, dynamicData);
    }
    public void RemoveItem(ItemStaticData data,int amount)
    {

    }
}