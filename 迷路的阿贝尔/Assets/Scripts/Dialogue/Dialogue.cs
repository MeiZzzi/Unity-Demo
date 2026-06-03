using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Dialogue : MonoBehaviour
{
    public Sprite characterSprite;
    public string characterName;
    private string[] txtData;
    private int index;
    private string content;
    private bool isPlayerDialogue;

    public event UnityAction OnDialogueOver;
    private void Start()
    {
    }
    private void GetDialogueTextFormFile(TextAsset dialogueTxtFile)
    {
        if (dialogueTxtFile == null) return;
        txtData = dialogueTxtFile.text.Split('\n');
    }
    public void CallDialogue(TextAsset dialogueTxtFile)
    {
        GetDialogueTextFormFile(dialogueTxtFile);
        PlayerInputManager.Instance.DisableInput();
        StartCoroutine(StartDialogue());
    }
    IEnumerator StartDialogue()
    {
        index = 0;
        ReadCharacterDialogue();
        while (true)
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
                        ReadCharacterDialogue();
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
            yield return null;
        }
        PlayerInputManager.Instance.EnableInput();
        OnDialogueOver?.Invoke();
    }

    void ReadCharacterDialogue()
    {
        while (true)
        {
            content = txtData[index++];
            if (content.StartsWith("P"))
            {
                isPlayerDialogue = true;
            }
            else if (content.StartsWith("N"))
            {
                isPlayerDialogue = false;
            }
            else
            {
                if (isPlayerDialogue)
                {
                    DialogueManager.Instance.PlayerDialogue(content);
                }
                else
                {
                    DialogueManager.Instance.NpcDialogue(content, characterName, characterSprite);
                }
                return;
            }
        }
    }
}