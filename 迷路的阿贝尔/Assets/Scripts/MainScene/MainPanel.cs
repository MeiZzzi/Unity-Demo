using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainPanel : MonoBehaviour, IUIPanel
{
    public CanvasGroup canvasGroup;
    public Button playBtn;
    public Button gameSettingBtn;
    public Button exitBtn;

    private void OnEnable()
    {
        playBtn.onClick.AddListener(PlayGame);
        gameSettingBtn.onClick.AddListener(GameSetting);
        exitBtn.onClick.AddListener(ExitGame);
    }
    private void OnDisable()
    {
        playBtn.onClick.RemoveListener(PlayGame);
        gameSettingBtn.onClick.RemoveListener(GameSetting);
        exitBtn.onClick.RemoveListener(ExitGame);
    }
    public void Update()
    {
        if (PanelManager.Instance.IsTopPanel(this)) PanelCheck();
    }
    private void PlayGame()
    {
        GameSceneManager.Instance.LoadScene("StartGame");
        canvasGroup.interactable = false;
    }
    private void GameSetting()
    {
        PanelManager.Instance.DisplayPanel(Panel.GameSettingPanel);
    }
    private void ExitGame()
    {
        PanelManager.Instance.SwitchPanel(Panel.ExitPanel);
    }
    #region UIPanel
    private readonly Panel panelType = Panel.MainPanel;
    public Panel PanelType => panelType;
    public void Display()
    {
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1;
    }
    public void Hide()
    {
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0;
    }
    private void OnDestroy()
    {
        PanelManager.Instance.RemovePanel(this);
    }
    public void PanelCheck()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ExitGame();
        }
    }
    #endregion
}