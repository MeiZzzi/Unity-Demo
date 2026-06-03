using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInfoPanel : MonoBehaviour,IGamePanel
{
    //Health
    public RectTransform health;
    private Slider healthSlider;
    private float healthRatio = 5f;
    private float currentHealth;
    private float maxHealth;
    //Power
    public RectTransform power;
    private Slider powerSlider;
    private float powerRatio = 4f;
    private float currentPower;
    private float maxPower;

    private Animator anim;

    private PanelType panelType = PanelType.PlayerInfoPanel;
    public PanelType EPanelType => panelType;

    private void Awake()
    {
        healthSlider = health.GetComponentInChildren<Slider>();
        powerSlider = power.GetComponentInChildren<Slider>();
        anim = GetComponent<Animator>();
        GameUIManager.Instance.AddPanel(this);
    }

    public void InitPlayerInformation(float healthValue, float powerValue)
    {
        health.sizeDelta = new Vector2(healthValue / healthRatio, health.sizeDelta.y);
        healthSlider.maxValue = healthValue;
        healthSlider.value = healthValue;
        currentHealth = healthValue;
        maxHealth = healthValue;
        power.sizeDelta = new Vector2(powerValue / powerRatio, power.sizeDelta.y);
        powerSlider.maxValue = powerValue;
        powerSlider.value = powerValue;
        currentPower = powerValue;
        maxPower = powerValue;
    }
    public void ChangeHealthValue(float value)
    {
        healthSlider.value = value;
    }
    public void ChangePowerValue(float value)
    {
        powerSlider.value = value;
    }

    public void Display()
    {
        anim.Play("Display");
    }

    public void Hide()
    {
        anim.Play("Hide");
    }

    public void PanelCheck()
    {
        throw new System.NotImplementedException();
    }
}