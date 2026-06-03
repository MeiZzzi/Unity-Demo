using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class PlotAnimation_2_TimeLine : MonoBehaviour
{
    public PlayableAsset playableAsset;
    public Player player;
    public float moveSpeed = 3.0f;
    public Vector2 targetPostion;
    public Vector2 jumpDirection;
    public PlayerDialogue playerDialogue;
    public List<TextAsset> dialogueTxtFileList;
    private int index = 0;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            TimeLineManager.Instance.triggerEvent = DisableInput;
            TimeLineManager.Instance.Play(playableAsset);
        }
    }

    void DisableInput()
    {
        PlayerInputManager.Instance.DisableInput();

        if (player.FacingDirection == (int)FacingDirection.Left)
        {
            StartCoroutine(CheckPlayerFlip());
        }
        TimeLineManager.Instance.triggerEvent = CallDialogue;
    }
    void CallDialogue()
    {
        TimeLineManager.Instance.Pause();
        playerDialogue.CallDialogue(dialogueTxtFileList[index]);
        index++;
        playerDialogue.OnDialogueOver += DialogueOver;
    }

    void DialogueOver()
    {
        playerDialogue.OnDialogueOver -= DialogueOver;
        player.Anim.Play("Move");
        player.enabled = false;
        StartCoroutine(PlayerMove());
    }
    IEnumerator PlayerMove()
    {
        while (Vector2.Distance(player.transform.position, targetPostion) > 0.01f)
        {
            player.transform.position = Vector2.MoveTowards(player.transform.position, targetPostion, moveSpeed * Time.deltaTime);
            yield return null;
        }
        player.Anim.Play("Jump");
        player.RB.AddForce(jumpDirection, ForceMode2D.Impulse);
        while (player.RB.velocity.y > 0)
        {
            yield return null;
        }
        player.Anim.Play("Fall");
    }
    IEnumerator CheckPlayerFlip()
    {
        while (player.CheckIfTouchingGround() == false)
        {
            yield return null;
        }
        player.Flip();
    }
}