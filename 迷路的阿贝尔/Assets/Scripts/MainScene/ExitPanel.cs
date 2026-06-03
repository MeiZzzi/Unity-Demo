using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ExitPanel : MonoBehaviour, IUIPanel
{
    private readonly Panel panelType = Panel.ExitPanel;
    public Panel PanelType => panelType;
    [SerializeField]
    private Button confirmBtn, cancelBtn;
    private void Awake()
    {
        confirmBtn.onClick.AddListener(Confirm);
        cancelBtn.onClick.AddListener(Cancel);
    }
    private void Update()
    {
        if (PanelManager.Instance.IsTopPanel(this)) PanelCheck();
    }
    public void Display()
    {
        gameObject.SetActive(true);
    }
    public void Hide()
    {
        Destroy(gameObject);
    }
    private void OnDestroy()
    {
        PanelManager.Instance.RemovePanel(this);
    }
    public void PanelCheck()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cancel();
        }
    }
    private void Confirm()
    {
        Application.Quit();
    }
    private void Cancel()
    {
        PanelManager.Instance.SwitchPanel(Panel.MainPanel);
    }
}