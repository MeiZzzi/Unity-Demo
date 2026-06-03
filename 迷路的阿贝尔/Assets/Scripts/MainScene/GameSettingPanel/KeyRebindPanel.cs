using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class KeyRebindPanel : MonoBehaviour
{
    [Header("UI")]
    [SerializeField]
    private Text keybindingNameText;
    [SerializeField]
    private Text toolTipsText;
    [SerializeField]
    private Image keybindingImage;
    [SerializeField]
    private Button backBtn, cancelBtn, confirmBtn;
    private UnityEvent OnConfirmEvent = new UnityEvent();
    private UnityEvent OnCancelEvent = new UnityEvent();

    #region ÖØÐÂ°ó¶¨
    private InputActionRebindingExtensions.RebindingOperation rebindingOperation;
    #endregion

    private void OnEnable()
    {
        backBtn.onClick.AddListener(OnCancelBtnClick);
        cancelBtn.onClick.AddListener(OnCancelBtnClick);
        confirmBtn.onClick.AddListener(OnConfirmBtnClick);
    }
    private void OnDisable()
    {
        backBtn.onClick.RemoveListener(OnCancelBtnClick);
        cancelBtn.onClick.RemoveListener(OnCancelBtnClick);
        confirmBtn.onClick.RemoveListener(OnConfirmBtnClick);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OnCancelBtnClick();
        }
    }
    private void OnCancelBtnClick()
    {
        OnCancelEvent?.Invoke();
        Hide();
    }
    private void OnConfirmBtnClick()
    {
        OnConfirmEvent?.Invoke();
        Hide();
    }
    public void OnCancel(UnityAction callback)
    {
        OnCancelEvent.AddListener(callback);
    }
    public void OnConfirm(UnityAction callback)
    {
        OnConfirmEvent.AddListener(callback);
    }
    public void Display(string keybindingName, string keybindingString, Sprite keybindingSprite,
        InputActionReference inputActionReference, int bindingIndex)
    {
        keybindingNameText.text = keybindingName;
        keybindingImage.sprite = keybindingSprite;
        gameObject.SetActive(true);
        PerformInteractiveRebind(inputActionReference.action, bindingIndex);
    }
    public void Hide()
    {
        rebindingOperation?.Cancel();
        gameObject.SetActive(false);
        OnConfirmEvent.RemoveAllListeners();
        OnCancelEvent.RemoveAllListeners();
    }
    private void PerformInteractiveRebind(InputAction action, int bindingIndex)
    {
        if (action == null || bindingIndex < 0) return;
        action.Disable();
        rebindingOperation = action.PerformInteractiveRebinding(bindingIndex);
        rebindingOperation.OnComplete(operation =>
            {
                string keybindingString = action.bindings[bindingIndex].ToDisplayString();
                if (keybindingImage != null)
                {
                    if (KeybindingSprites.Instance.GetSpriteFormKeyName(keybindingString, out Sprite sprite))
                    {
                        keybindingImage.sprite = sprite;
                    }
                }
                action.Enable();
                operation.Dispose();
                rebindingOperation = null;
                Debug.Log(keybindingString);
                PerformInteractiveRebind(action, bindingIndex);
            });
        rebindingOperation.OnCancel(operation =>
        {
            action.actionMap.Enable();
            operation.Dispose();
            rebindingOperation = null;
        });
        //rebindingOperation.WithControlsExcluding("Mouse");
        rebindingOperation.Start();
    }
}