using System.Collections.Generic;
using UnityEngine;

public class AbilityUsedUI : MonoBehaviour
{
    private List<AbilitySlotUI> abilitySlots;
    public GameObject abilitySlotPrefab;
    private void Awake()
    {
        if (abilitySlots == null)
        {
            InitAbilitySlots();
        }
    }
    public void InitAbilitySlots()
    {
        abilitySlots = new List<AbilitySlotUI>();
        foreach (var item in GetComponentsInChildren<AbilitySlotUI>())
        {
            abilitySlots.Add(item);
        }
    }
    public void UpdateAbilitySlotNumbers(int amount)
    {
        if (abilitySlots == null)
        {
            InitAbilitySlots();
        }
        if (abilitySlots.Count == amount && amount < 0)
        {
            return;
        }
        else if (abilitySlots.Count > amount)
        {
            for (int i = abilitySlots.Count - amount; i > 0; i--)
            {
                Destroy(abilitySlots[abilitySlots.Count - 1]);
                abilitySlots.RemoveAt(abilitySlots.Count - 1);
            }
        }
        else
        {
            for (int i = amount - abilitySlots.Count; i > 0; i--)
            {
                var abilitySlotGO = Instantiate(abilitySlotPrefab, transform);
                abilitySlots.Add(abilitySlotGO.GetComponent<AbilitySlotUI>());
            }
        }
    }
    public void EquipTheAbility(int index, Ability ability)
    {
        abilitySlots[index].SetAbility(ability);
    }
    public void UnloadingAbility(int index)
    {
        abilitySlots[index].SetAbility(null);
    }
}