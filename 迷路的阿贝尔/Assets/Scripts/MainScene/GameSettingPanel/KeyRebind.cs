using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

[ExecuteInEditMode]
public class KeyRebind : MonoBehaviour
{
    [Header("°´¼üÐÅÏ¢")]
    public string actionName;
    public InputActionReference inputActionReference;
    public int index;
    public string actionBindingString;
    public KeyRebindPanel keyRebindPanel;
    private string startBindingPath;

    [Header("UI")]
    public Text actionNameText;
    public Image keybindingImage;
    public Text textImage;
    public Button keyRebindBtn;

    private void OnEnable()
    {
        UpdateUI();
        keyRebindBtn.onClick.AddListener(PerformInteractiveRebind);
    }
    private void OnDisable()
    {
        keyRebindBtn.onClick.RemoveListener(PerformInteractiveRebind);
    }
    public void RestoreDefaultSetting()
    {
        inputActionReference.action.RemoveBindingOverride(index);
        UpdateUI();
    }
    private void PerformInteractiveRebind()
    {
        startBindingPath = inputActionReference.action.bindings[index].effectivePath;
        keyRebindPanel.OnCancel(() => { inputActionReference.action.ApplyBindingOverride(index, startBindingPath);  });
        keyRebindPanel.OnConfirm(UpdateUI);
        keyRebindPanel.Display(actionName, actionBindingString, keybindingImage.sprite, inputActionReference, index);
    }

    private void GetBindingInfo()
    {
        index = Mathf.Clamp(index, 0, inputActionReference.action.bindings.Count - 1);
        if (string.IsNullOrEmpty(actionName))
        {
            if (actionNameText != null)
            {
                actionName = actionNameText.text;
            }
        }
        else
        {
            actionNameText.text = actionName;
        }
    }
    private void UpdateUI()
    {
        actionBindingString = inputActionReference.action.bindings[index].ToDisplayString();
        if (KeybindingSprites.Instance.GetSpriteFormKeyName(actionBindingString, out var sprite))
        {
            keybindingImage.sprite = sprite;
        }
    }
    private void OnValidate()
    {
        if (inputActionReference == null) return;
        GetBindingInfo();
        UpdateUI();
    }
}