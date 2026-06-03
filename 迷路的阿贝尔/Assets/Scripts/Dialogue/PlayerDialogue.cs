using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PlayerDialogue : MonoBehaviour
{
    private TextAsset dialogueTxtFile;
    private string[] txtData;
    private int index;
    private string content;
    public event UnityAction OnDialogueOver;

    public void GetDialogueTextFormFile()
    {
        if (dialogueTxtFile == null) return;
        txtData = dialogueTxtFile.text.Split('\n');
    }
    public void CallDialogue(TextAsset dialogueTxtFile)
    {
        this.dialogueTxtFile = dialogueTxtFile;
        GetDialogueTextFormFile();
        StartCoroutine(StartDialogue());
    }
    IEnumerator StartDialogue()
    {
        index = 0;
        content = txtData[index++];
        DialogueManager.Instance.PlayerDialogue(content);
        while (true)
        {
            if (GameManager.Instance.IsGamePlaying)
            {
                if (index < txtData.Length)
                {
                    if (Input.GetMouseButtonDown(0))
                    {
                        if (DialogueManager.Instance.IsDialoguePlaying)
                        {
                            DialogueManager.Instance.SkipDialogue();
                        }
                        else
                        {
                            content = txtData[index++];
                            DialogueManager.Instance.PlayerDialogue(content);
                        }
                    }
                }
                else if (Input.GetMouseButtonDown(0))
                {
                    if (DialogueManager.Instance.IsDialoguePlaying)
                    {
                        DialogueManager.Instance.SkipDialogue();
                    }
                    else
                    {
                        DialogueManager.Instance.DialogueOver();
                        break;
                    }
                }
            }
            yield return null;
        }
        OnDialogueOver?.Invoke();
    }
}