using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class TimeLine_2 : MonoBehaviour
{
    public PlayableAsset playableAsset;
    public Boss1 bossController;

    public void Init()
    {
        TimeLineManager.Instance.triggerEvent = DisableInput;
        TimeLineManager.Instance.Play(playableAsset);
    }
    private void DisableInput()
    {
        PlayerInputManager.Instance.DisableInput();
        bossController.enabled = false;
        TimeLineManager.Instance.triggerEvent = EnableInput;
    }
    private void EnableInput()
    {
        PlayerInputManager.Instance.EnableInput();
        bossController.enabled = true;
    }
}