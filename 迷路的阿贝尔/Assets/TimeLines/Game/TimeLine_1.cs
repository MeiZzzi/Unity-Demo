using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class TimeLine_1 : MonoBehaviour
{
    public Player player;
    public PlayableAsset playableAsset;
    public PlayerDialogue playerDialogue;
    public TextAsset dialogueTxtFile;

    public void Start()
    {
        Init();
        TimeLineManager.Instance.Play(playableAsset);
    }
    public void Init()
    {
        TimeLineManager.Instance.triggerEvent = DisableInput;
    }
    public void DisableInput()
    {
        player.enabled = false;
        PlayerInputManager.Instance.DisableInput();
        TimeLineManager.Instance.triggerEvent = CallDialogue;
    }
    public void CallDialogue()
    {
        player.enabled = true;
        playerDialogue.CallDialogue(dialogueTxtFile);
        playerDialogue.OnDialogueOver += EnableInput;
    }
    public void EnableInput()
    {
        PlayerInputManager.Instance.EnableInput();
        playerDialogue.OnDialogueOver -= EnableInput;
    }
}