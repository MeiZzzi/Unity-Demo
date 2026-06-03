using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class FrameOptionPanel : MonoBehaviour,IOptionPanel
{
    [SerializeField] private string panelName;
    public string PanelName => panelName;

    [SerializeField]private Button panelButton;
    public Button PanelButton => panelButton;

    #region 显示分辨率参数
    private FullScreenMode windowedMode;
    private Resolution resolution;
    #endregion

    #region 具体选项
    public ContentItem windowedMode_ContentItem;
    public ContentItem resolution_ContentItem;
    #endregion

    private void OnEnable()
    {
        UpdateWindowedMode();
        UpdateResolution();
        resolution_ContentItem.OnValueChanged.AddListener(() => { UpdateResolution(); ApplyChanges(); });
        windowedMode_ContentItem.OnValueChanged.AddListener(() => { UpdateWindowedMode(); ApplyChanges(); });
    }
    private void OnDisable()
    {
        resolution_ContentItem.OnValueChanged?.RemoveAllListeners();
        windowedMode_ContentItem.OnValueChanged?.RemoveAllListeners();
    }
    private void UpdateWindowedMode()
    {
        string tempContent = windowedMode_ContentItem.GetCurrentContent();
        if (tempContent == "无边框模式")
        {
            resolution_ContentItem.RestoreDefault();
            resolution_ContentItem.SetInteractable(false);
            resolution.width = 1920;
            resolution.height = 1080;
        }
        else
        {
            resolution_ContentItem.SetInteractable(true);
        }
        switch (tempContent)
        {
            case "无边框模式":
                windowedMode = FullScreenMode.FullScreenWindow;
                break;
            case "窗口":
                windowedMode = FullScreenMode.Windowed;
                break;
            case "全屏幕":
                windowedMode = FullScreenMode.ExclusiveFullScreen;
                break;
        }
    }

    private void UpdateResolution()
    {
        string tempContent = resolution_ContentItem.GetCurrentContent();
        var data = tempContent.Split('x');
        resolution.width = int.Parse(data[0]);
        resolution.height = int.Parse(data[1]);
    }

    public void ApplyChanges()
    {
        Screen.SetResolution(resolution.width, resolution.height, windowedMode);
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
        windowedMode_ContentItem.RestoreDefault();
        resolution_ContentItem.RestoreDefault();
    }
    private void OnValidate()
    {
        if (PanelButton != null)
        {
            panelName = PanelButton.GetComponentInChildren<Text>().text;
        }
    }
}