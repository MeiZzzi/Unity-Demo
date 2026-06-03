using UnityEngine;
using System.Collections;
using UnityEngine.Playables;

public class OpeningAnimation_TimeLine : MonoBehaviour
{
    public PlayableAsset playableAsset;
    public PlayerDialogue playerDialogue;
    public TextAsset dialogueTxtFile;
    public Animator tipsButtonAnim;
    public Collider2D playerBodyCollider;

    private void Start()
    {
        TimeLineManager.Instance.triggerEvent = DisableInput;
        TimeLineManager.Instance.Play(playableAsset);
    }
    void DisableInput()
    {
        PlayerInputManager.Instance.DisableInput();
        TimeLineManager.Instance.triggerEvent = CallDialogue;
    }
    void CallDialogue()
    {
        playerBodyCollider.enabled = true;
        playerDialogue.CallDialogue(dialogueTxtFile);
        playerDialogue.OnDialogueOver += DialogueOver;
    }
    void DialogueOver()
    {
        playerDialogue.OnDialogueOver -= DialogueOver;
        PlayerInputManager.Instance.EnableInput();
        StartCoroutine(ChangeTipsGroupAlpha());
    }
    IEnumerator ChangeTipsGroupAlpha()
    {
        tipsButtonAnim.Play("Display");
        while (PlayerInputManager.Instance.PlayerInputHander.NormalInputX == 0 &&
               PlayerInputManager.Instance.PlayerInputHander.JumpInput == false)
        {
            yield return null;
        }
        tipsButtonAnim.Play("Hide");
    }
}