using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(fileName = "QuestData", menuName = "ScriptableObjects/QuestData")]
public class QuestData_SO : ScriptableObject
{
    public string id;
    public string displayName;
    public string description;
    [TextArea]
    public string detailedDescription;

    public UnityAction onQuestCompleted;
}