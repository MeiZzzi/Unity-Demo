using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AbilityPool : MonoBehaviour
{
    private List<AbilityUI> abilityList;
    private void Awake()
    {
        abilityList = new List<AbilityUI>();
        int index = 0;
        foreach (var item in GetComponentsInChildren<AbilityUI>())
        {
            abilityList.Add(item);
            if (index < AbilityManager.Instance.Abilities.Count)
            {
                item.SetAbility(AbilityManager.Instance.Abilities[index]);
                index++;
            }
        }
    }
}