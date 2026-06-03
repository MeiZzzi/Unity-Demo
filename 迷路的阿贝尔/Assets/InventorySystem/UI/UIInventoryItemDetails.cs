using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIInventoryItemDetails : MonoBehaviour
{
    public Image image;
    public Text nameText;
    public Text infoText;

    public void SetItem(Item item)
    {
        image.sprite = item.StaticData.sprite;
        nameText.text = item.StaticData.name;
        infoText.text = item.StaticData.detailedDescription;
    }
}