using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIInvetorySlot : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image image;
    [SerializeField] private Text heldNumText;
    [SerializeField] private Item itemStored;

    private void OnEnable()
    {
        button.onClick.AddListener(Selected);
    }
    private void OnDisable()
    {
        button.onClick.RemoveListener(Selected);
    }
    public void SetItem(Item item)
    {
        image.sprite = item.StaticData.sprite;
        heldNumText.text = item.DynamicData.number.ToString();
        itemStored = item;
    }
    public void Selected()
    {
        InventoryTest.Instance.uiInventory.ShowItemDetails(itemStored);
    }
    public void Nomal()
    {

    }
}