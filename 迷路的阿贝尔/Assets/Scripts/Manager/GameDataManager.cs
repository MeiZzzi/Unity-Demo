using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDataManager : Singleton<GameDataManager>
{
    private const string abilitesDataPath = "Data/AbilitiesData";
    private const string itemsDataPath = "Data/Items";
    public readonly AbilitiesData_SO abilitiesData;
    public readonly ItemsData_SO itemsData;

    private GameDataManager()
    {
        abilitiesData = Resources.Load<AbilitiesData_SO>(abilitesDataPath);
        itemsData = Resources.Load<ItemsData_SO>(itemsDataPath);
    }
}