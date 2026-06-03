using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AbilityUI : MonoBehaviour,IPointerEnterHandler,ISelectHandler,IDeselectHandler
{
    public Image image;
    public CanvasGroup canvasGroup;
    public Button button;
    private Ability ability;
    private bool isUsed;

    private void OnEnable()
    {
        button.onClick.AddListener(OnClicked);
    }
    private void OnDisable()
    {
        button.onClick.RemoveListener(OnClicked);
    }
    private void OnClicked()
    {
        if (isUsed)
        {
            AbilityManager.Instance.UnloadingAbility(ability);
        }
        else
        {
            AbilityManager.Instance.EquipTheAbility(ability);
        }
    }
    private void EquipTheAbility()
    {
        canvasGroup.alpha = 0.5f;
        isUsed = true;
    }
    public void UnloadingAbility()
    {
        canvasGroup.alpha = 1f;
        isUsed = false;
    }
    public void SetAbility(Ability ability)
    {
        this.ability = ability;
        this.ability.OnEquipped += EquipTheAbility;
        this.ability.OnUnloaded += UnloadingAbility;
        image.sprite = ability.sprite;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        button.Select();
    }
    public void OnSelect(BaseEventData eventData)
    {
        AbilityManager.Instance.SetViewingAbility(ability);
    }
    public void OnDeselect(BaseEventData eventData)
    {

    }
    private void OnDestroy()
    {
        ability.OnEquipped -= EquipTheAbility;
        ability.OnUnloaded -= UnloadingAbility;
    }
}