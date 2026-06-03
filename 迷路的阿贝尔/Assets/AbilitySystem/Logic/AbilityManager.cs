using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AbilityManager : SingletonMono<AbilityManager>
{
    private AbilitiesData_SO abilitiesData;
    public List<Ability> Abilities => abilitiesData.abilities;

    private const string dataPath= "Data/AbilitiesData";
    private const int maxAbilityCount = 8;
    private Ability[] abilitiesUesd;
    public AbilityUsedUI abilityUsedUI;
    public AbilityDetails abilityDetails;

    private AbilityManager()
    {

    }
    protected override void Awake()
    {
        base.Awake();
        Init();
    }
    struct student
    {
        public int name;
    }
    private void Init()
    {
        abilitiesData = Resources.Load<AbilitiesData_SO>(dataPath);
        abilitiesUesd = new Ability[maxAbilityCount];
        abilityUsedUI.UpdateAbilitySlotNumbers(maxAbilityCount);
    }
    public void EquipTheAbility(Ability ability)
    {
        if (TryGetAbility(null, out int index))
        {
            abilitiesUesd[index] = ability;
            abilityUsedUI.EquipTheAbility(index, ability);
            ability?.OnEquipped();
        }
    }
    public void UnloadingAbility(Ability ability)
    {
        if (TryGetAbility(ability, out int index))
        {
            abilitiesUesd[index] = null;
            abilityUsedUI.UnloadingAbility(index);
            ability?.OnUnloaded();
        }
    }
    private bool TryGetAbility(Ability ability, out int index)
    {
        index = -1;
        for (int i = 0; i < abilitiesUesd.Length; i++)
        {
            if (abilitiesUesd[i] == ability)
            {
                index = i;
                return true;
            }
        }
        return false;
    }
    public void SetViewingAbility(Ability ability)
    {
        abilityDetails.SetViewingAbility(ability);
    }
}