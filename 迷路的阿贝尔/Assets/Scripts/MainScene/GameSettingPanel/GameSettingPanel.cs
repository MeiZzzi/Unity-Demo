using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameSettingPanel : MonoBehaviour, IUIPanel
{
    public Button backBtn;
    public Button RestoreDefaultBtn;
    public KeyRebindPanel keyRebindPannel;
    public ConfirmationPanel confirmationPanel;

    public List<GameObject> optionGameObjects;
    private List<IOptionPanel> optionPanels;
    private IOptionPanel currentPanel;
    private IOptionPanel defaultPanel;

    private void OnEnable()
    {
        backBtn.onClick.AddListener(OnBackBtnClick);
        RestoreDefaultBtn.onClick.AddListener(OnRestoreDefaultBtnClick);

        if (defaultPanel != null)
        {
            currentPanel = defaultPanel;
            currentPanel.PanelButton.Select();
            currentPanel.Display();
        }
    }
    private void OnDisable()
    {
        backBtn.onClick.RemoveListener(OnBackBtnClick);
        RestoreDefaultBtn.onClick.RemoveListener(OnRestoreDefaultBtnClick);
        currentPanel.Hide();
    }
    private void Awake()
    {
        optionPanels = new List<IOptionPanel>();
        foreach (var item in optionGameObjects)
        {
            var tempOptionPanel = item.GetComponent<IOptionPanel>();
            tempOptionPanel.PanelButton.onClick.AddListener(() => DisplayPanel(tempOptionPanel));
            optionPanels.Add(item.GetComponent<IOptionPanel>());
        }
        if (optionPanels.Count > 0)
        {
            currentPanel = optionPanels[0];
            defaultPanel = optionPanels[0];
        }
    }
    private void Update()
    {
        if (PanelManager.Instance.IsTopPanel(this))
        {
            PanelCheck();
        }
    }
    private void DisplayPanel(IOptionPanel panel)
    {
        currentPanel.Hide();
        currentPanel = panel;
        currentPanel.Display();
    }
    private void OnBackBtnClick()
    {
        PanelManager.Instance.HidePanel(panelType);
    }
    private void OnRestoreDefaultBtnClick()
    {
        confirmationPanel.Display(currentPanel.PanelName, () => currentPanel.RestoreDefaultSettings());
    }
    private readonly Panel panelType = Panel.GameSettingPanel;
    public Panel PanelType => panelType;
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
        PanelManager.Instance?.RemovePanel(this);
    }
    public void PanelCheck()
    {
        if (!keyRebindPannel.gameObject.activeSelf && !confirmationPanel.gameObject.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                OnRestoreDefaultBtnClick();
            }
            else if (Input.GetKeyDown(KeyCode.Escape))
            {
                OnBackBtnClick();
            }
        }
    }
}