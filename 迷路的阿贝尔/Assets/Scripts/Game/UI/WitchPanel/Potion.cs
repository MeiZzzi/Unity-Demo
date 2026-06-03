using UnityEngine;
using UnityEngine.UI;

public class Potion : MonoBehaviour
{
    public D_Potion data;
    public WitchPanel witchPanel;
    public Button potionButton;
    public Image potionImage;
    public Text priceText;

    public Potion(WitchPanel witchPanel)
    {
        this.witchPanel = witchPanel;
    }
    void Start()
    {
        potionButton.onClick.AddListener(delegate () { witchPanel.SetCurrentSelectedItem(this); });
        potionImage.sprite = data.potionSprite;
        priceText.text = data.price.ToString();
    }
}