using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AbilitySlotUI : MonoBehaviour,ISelectHandler,IPointerEnterHandler,IPointerExitHandler
{
    public Image image;
    public Button button;
    private Ability ability;

    public void Awake()
    {
        button.interactable = false;
    }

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
        if (ability != null)
        {
            AbilityManager.Instance.UnloadingAbility(ability);
        }
    }
    public void SetAbility(Ability ability)
    {
        this.ability = ability;
        image.sprite = ability?.sprite;
    }
    public void OnSelect(BaseEventData eventData)
    {
        AbilityManager.Instance.SetViewingAbility(ability);
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (ability != null)
        {
            button.interactable = true;
            button.Select();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        button.interactable = false;
    }
}