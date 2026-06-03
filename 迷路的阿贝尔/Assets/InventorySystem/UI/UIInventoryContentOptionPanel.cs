using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIInventoryContentOptionPanel : MonoBehaviour
{
    [SerializeField]private UIInvetorySlot slotPrefab;
    [SerializeField]private Transform slotRoot;
   
    public ItemType itemStoredType;
    public event UnityAction OnDisplayed;
    public event UnityAction OnHidden;

    private List<UIInvetorySlot> uiInvetorySlotList = new List<UIInvetorySlot>();
    private UIInvetorySlot currentSelectedSlot;

    public void CreateSlot(Item item)
    {
        UIInvetorySlot slot = Instantiate(slotPrefab.gameObject, slotRoot).GetComponent<UIInvetorySlot>();
        slot.SetItem(item);
        uiInvetorySlotList.Add(slot);
    }
    public void Clear()
    {
        uiInvetorySlotList.Clear();
        while (slotRoot.childCount > 0)
        {
            DestroyImmediate(slotRoot.GetChild(0));
        }
    }
    public void Display()
    {
        gameObject.SetActive(true);
        if (currentSelectedSlot == null)
        {
            currentSelectedSlot = uiInvetorySlotList[0];
        }
        currentSelectedSlot.Selected();
        OnDisplayed?.Invoke();
    }
    public void Hide()
    {
        gameObject.SetActive(false);
        OnHidden?.Invoke();
    }
}