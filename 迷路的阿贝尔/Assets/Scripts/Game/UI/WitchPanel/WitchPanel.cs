using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WitchPanel : MonoBehaviour, IGamePanel
{
    [Header("ItemInfo")]
    public Image itemImage;
    public Text itemName;
    public Text itemInfoDetails;
    public Text itemPrice;
    public GameObject panel;

    private PanelType panelType = PanelType.WitchPanel;
    public PanelType EPanelType => panelType;

    private void Awake()
    {
        GameUIManager.Instance.AddPanel(this);
    }
    public void Display()
    {
        panel.SetActive(true);
    }

    public void Hide()
    {
        panel.SetActive(false);
    }

    public void SetCurrentSelectedItem(Potion potion)
    {
        itemImage.sprite = potion.data.potionSprite;
        itemName.text = potion.data.potionName;
        itemInfoDetails.text = potion.data.Infomation;
        itemPrice.text = potion.data.price.ToString();
    }

    public void PanelCheck()
    {
        throw new System.NotImplementedException();
    }
}