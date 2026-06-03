using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIInventoryContentOption : MonoBehaviour
{
    [SerializeField]private Button button;
    [SerializeField]private UIInventoryContentOptionPanel controlPanel;
    [SerializeField] private UIOption option;

    private bool isSelected;
    private void Awake()
    {
        isSelected = false;
    }
    private void OnEnable()
    {
        button.onClick.AddListener(Selected);
        controlPanel.OnDisplayed += Selected;
        controlPanel.OnHidden += Nomal;
    }
    private void OnDisable()
    {
        button.onClick.RemoveListener(Selected);
        controlPanel.OnDisplayed -= Selected;
        controlPanel.OnHidden -= Nomal;
    }
    public void Selected()
    {
        if (isSelected) return;
        isSelected = true;
        option.Selected();
        InventoryTest.Instance.uiInventory.DisplayContentPanel(controlPanel);
    }
    public void Nomal()
    {
        isSelected = false;
        option.Nomal();
    }
}