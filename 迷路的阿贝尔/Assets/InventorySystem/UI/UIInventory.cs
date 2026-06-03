using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIInventory : MonoBehaviour
{
    [SerializeField]private UIInventoryItemDetails uIItemDetails;
    [SerializeField] private List<UIInventoryContentOptionPanel> panelList;
    private UIInventoryContentOptionPanel currentContentPanel;

    private void Awake()
    {
        currentContentPanel = panelList[0];
    }
    private void OnEnable()
    {
        RefreshUI();
    }
    private void Start()
    {
        currentContentPanel.Display();
    }
    private void RefreshUI()
    {
        foreach (var panel in panelList)
        {
            panel.Clear();
            foreach (var item in InventoryManager.Instance.Data.GetItemList(panel.itemStoredType))
            {
                panel.CreateSlot(item);
            }
        }
    }
    public void ShowItemDetails(Item item)
    {
        uIItemDetails.SetItem(item);
    }
    public void DisplayContentPanel(UIInventoryContentOptionPanel panel)
    {
        if (currentContentPanel == panel) return;
        currentContentPanel?.Hide();
        currentContentPanel = panel;
        currentContentPanel.Display();
    }
}