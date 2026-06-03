using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ConfirmationPanel : MonoBehaviour
{
    [Header("UI")]
    public Text actionNameText;
    public Text toolTipsText;
    public Button cancelBtn;
    public Button confirmBtn;

    private UnityEvent OnConfirm;
    private void Awake()
    {
        OnConfirm = new UnityEvent();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OnCancelClick();
        }
    }
    private void OnEnable()
    {
        cancelBtn.onClick.AddListener(OnCancelClick);
        confirmBtn.onClick.AddListener(OnConfirmClick);
        cancelBtn.Select();
    }
    private void OnDisable()
    {
        cancelBtn.onClick.RemoveListener(OnCancelClick);
        confirmBtn.onClick.RemoveListener(OnConfirmClick);
    }
    private void OnCancelClick()
    {
        gameObject.SetActive(false);
        OnConfirm.RemoveAllListeners();
    }
    private void OnConfirmClick()
    {
        OnConfirm?.Invoke();
        OnCancelClick();
    }
    public void Display(string tipInfo, UnityAction callback)
    {
        actionNameText.text = $"恢复{tipInfo}默认设置";
        toolTipsText.text = $"确定要重置{tipInfo}所有设置吗？";
        gameObject.SetActive(true);
        OnConfirm.AddListener(callback);
    }
}