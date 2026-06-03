using UnityEngine.UI;

public interface IOptionPanel : IBasePanel
{
    string PanelName { get; }
    Button PanelButton { get; }
    void RestoreDefaultSettings();
}