using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName ="AbilitiesData",menuName ="ScriptableObjects/AbilitiesData")]
public class AbilitiesData_SO : ScriptableObject
{
    public List<Ability> abilities;
}

[System.Serializable]
public class Ability
{
    public string name;
    public Sprite sprite;
    [TextArea]
    public string info;

    public UnityAction OnEquipped;
    public UnityAction OnUnloaded;
}