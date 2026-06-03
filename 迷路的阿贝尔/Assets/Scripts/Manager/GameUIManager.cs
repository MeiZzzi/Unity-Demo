using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum PanelType
{
    PlayerInfoPanel,
    WitchPanel,
}
public class GameUIManager : SingletonMono<GameUIManager>
{
    private Dictionary<PanelType, IGamePanel> panelDic = new Dictionary<PanelType, IGamePanel>();
    private GameUIManager() { }
    private Stack<PanelType> displayedPanels = new Stack<PanelType>();
    private bool isStartCoroutine;
    public void AddPanel(IGamePanel panel)
    {
        if (!panelDic.ContainsKey(panel.EPanelType))
        {
            panelDic.Add(panel.EPanelType, panel);
        }
    }
    public T GetPanel<T>() where T : class, IGamePanel
    {
        T panel;
        foreach (var _panel in panelDic)
        {
            panel = _panel.Value as T;
            if (panel != null) return panel;
        }
        return default(T);
    }
    public void DisplayPanel(PanelType panel)
    {
        Time.timeScale = 0;
        PlayerInputManager.Instance.DisableInput();
        panelDic[panel].Display();
        if (panel != PanelType.PlayerInfoPanel)
        {
            displayedPanels.Push(panel);
            if (isStartCoroutine == false)
            {
                StartCoroutine(CheckClosePanel());
            }
        }
    }
    public void HidePanel(PanelType panel)
    {
        Time.timeScale = 1;
        panelDic[panel].Hide();
        PlayerInputManager.Instance.EnableInput();
    }
    IEnumerator CheckClosePanel()
    {
        isStartCoroutine = true;
        yield return new WaitForSecondsRealtime(0.01f);
        while (displayedPanels.Count > 0)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                HidePanel(displayedPanels.Pop());
            }
            yield return null;
        }
        isStartCoroutine = false;
    }
}