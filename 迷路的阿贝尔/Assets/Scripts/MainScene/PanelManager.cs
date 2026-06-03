using System.Collections.Generic;
using UnityEngine;
public enum Panel
{
    MainPanel,
    GameSettingPanel,
    KeyRebindPanel,
    ConfirmationPanel,
    GamePausePanel,
    ExitPanel
}
public class PanelManager : Singleton<PanelManager>
{
    private const string mainPanelPath = "Prefab/Panel/MainPanel";
    private const string gameSettingPanelPath = "Prefab/Panel/GameSetttingPanel";
    private const string keyRebindPanelPath = "Prefab/Panel/KeyRebindPanel";
    private const string exitPanelPath = "Prefab/Panel/ExitPanel";
    private const string confirmationPanelPath = "Prefab/Panel/ConfirmationPanel";
    private const string gamePausePath = "Prefab/Panel/GamePausePanel";

    private IUIPanel currentPanel;

    private Dictionary<Panel, string> panelPathDict;
    private Dictionary<Panel, GameObject> panelPrefabDict;
    private List<IUIPanel> displayedPanels;

    private PanelManager()
    {
        Init();
    }
    private void Init()
    {
        panelPrefabDict = new Dictionary<Panel, GameObject>();
        displayedPanels = new List<IUIPanel>();
        panelPathDict = new Dictionary<Panel, string>()
        {
            {Panel.MainPanel,mainPanelPath },
            {Panel.GameSettingPanel,gameSettingPanelPath },
            {Panel.ConfirmationPanel,confirmationPanelPath },
            {Panel.KeyRebindPanel,keyRebindPanelPath },
            {Panel.ExitPanel,exitPanelPath},
            {Panel.GamePausePanel,gamePausePath}
        };
    }
    public void SetCurrentPanel(IUIPanel panel)
    {
        currentPanel = panel;
        displayedPanels.Add(currentPanel);
    }
    public bool IsTopPanel(IUIPanel panel)
    {
        return panel == currentPanel;
    }
    public void DisplayPanel(Panel panelType)
    {
        foreach (var _panel in displayedPanels)
        {
            if (_panel.PanelType == panelType)
            {
                _panel.Display();
                currentPanel = _panel;
                return;
            }
        }
        if (!panelPrefabDict.TryGetValue(panelType, out GameObject panelPrefab))
        {
            panelPrefab = Resources.Load<GameObject>(panelPathDict[panelType]);
            panelPrefabDict.Add(panelType, panelPrefab);
        }
        var panelGO = Object.Instantiate(panelPrefab);
        IUIPanel panel = panelGO.GetComponent<IUIPanel>();
        panel.Display();
        displayedPanels.Add(panel);
        currentPanel = panel;
    }
    public void HidePanel(Panel panelType)
    {
        foreach (var panel in displayedPanels)
        {
            if (panel.PanelType == panelType)
            {
                RemovePanel(panel);
                panel.Hide();
                return;
            }
        }
    }
    public void SwitchPanel(Panel panelType)
    {
        currentPanel.Hide();
        DisplayPanel(panelType);
    }
    public void RemovePanel(IUIPanel panel)
    {
        displayedPanels.Remove(panel);
        if (currentPanel == panel)
        {
            if (displayedPanels.Count > 0) currentPanel = displayedPanels[displayedPanels.Count - 1];
            else currentPanel = null;
        }
    }
}