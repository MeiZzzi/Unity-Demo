using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AbilityDetails : MonoBehaviour
{
    public Image abilityImage;
    public Text abilityName;
    public Text abilityInfo;

    public void SetViewingAbility(Ability ability)
    {
        abilityImage.sprite = ability.sprite;
        abilityName.text = ability.name;
        abilityInfo.text = ability.info;
    }
}