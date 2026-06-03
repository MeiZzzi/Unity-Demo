using UnityEngine;
using UnityEngine.UI;

public class GamePausePanel : MonoBehaviour, IUIPanel
{
    public CanvasGroup canvasGroup;
    public Button resumeBtn;
    public Button settingBtn;
    public Button exitBtn;
    private void Awake()
    {
        PanelManager.Instance.SetCurrentPanel(this);
    }
    private void Update()
    {
        if (PanelManager.Instance.IsTopPanel(this))
        {
            PanelCheck();
        }
    }
    private void OnEnable()
    {
        resumeBtn.onClick.AddListener(ResumeGame);
        settingBtn.onClick.AddListener(GameSetting);
        exitBtn.onClick.AddListener(ReturnToHome);
    }
    private void OnDisable()
    {
        resumeBtn.onClick.RemoveListener(ResumeGame);
        settingBtn.onClick.RemoveListener(GameSetting);
        exitBtn.onClick.RemoveListener(ReturnToHome);
    }
    private void ResumeGame()
    {
        Hide();
    }

    private void GameSetting()
    {
        PanelManager.Instance.DisplayPanel(Panel.GameSettingPanel);
    }

    private void ReturnToHome()
    {
        GameSceneManager.Instance.LoadScene("MainScene");
    }
    private void OnDestroy()
    {
        PanelManager.Instance.RemovePanel(this);
    }
    #region IUIPanel
    private readonly Panel panelType = Panel.GamePausePanel;

    public Panel PanelType => panelType;
    public void Display()
    {
        canvasGroup.alpha = 1;
        canvasGroup.blocksRaycasts = true;
        GameManager.Instance.PauseGame();
    }

    public void Hide()
    {
        canvasGroup.alpha = 0;
        canvasGroup.blocksRaycasts = false;
        GameManager.Instance.ResumeGame();
    }
    public void PanelCheck()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (canvasGroup.alpha == 1)
            {
                Hide();
            }
            else Display();
        }
    }
    #endregion
}