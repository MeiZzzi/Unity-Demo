using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class KeybindingOptionPanel : MonoBehaviour, IOptionPanel
{
    [SerializeField] private string panelName;
    public string PanelName => panelName;

    [SerializeField] private Button panelButton;
    public Button PanelButton => panelButton;
    public InputActionAsset actions;
    public List<KeyRebind> keys;
    private void OnEnable()
    {
        var rebinds = PlayerPrefs.GetString("Keybindings");
        if (!string.IsNullOrEmpty(rebinds))
        {
            actions.LoadBindingOverridesFromJson(rebinds);
        }
    }
    private void OnDisable()
    {
        var rebinds = actions.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString("Keybindings", rebinds);
    }
    public void Display()
    {
        gameObject.SetActive(true);
    }
    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void RestoreDefaultSettings()
    {
        foreach(var key in keys)
        {
            key.RestoreDefaultSetting();
        }
    }

    private void OnValidate()
    {
        if (PanelButton != null)
        {
            panelName = PanelButton.GetComponentInChildren<Text>().text;
        }
    }
}