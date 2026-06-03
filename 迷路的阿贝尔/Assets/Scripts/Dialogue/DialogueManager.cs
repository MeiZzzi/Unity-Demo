using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : SingletonMono<DialogueManager>
{
    //Player Panel
    [SerializeField] private GameObject playerDialoguePanel;
    [SerializeField] private Text playerDialogueText;

    //NPC Panel
    [SerializeField] private GameObject npcDialoguePanel;
    [SerializeField] private Text npcDialogueText;
    [SerializeField] private Text npcNameText;
    [SerializeField] private Image npcImage;

    public float textIntervalTime = 0.15f;
    public bool IsDialoguePlaying { get; private set; }
    private GameObject currentDialoguePanel;
    private Text currentDialogueText;
    private string dialogueContent;
    public void PlayerDialogue(string content)
    {
        currentDialoguePanel?.SetActive(false);
        currentDialoguePanel = playerDialoguePanel;
        StartCoroutine(Dialogue(playerDialogueText, content));
    }
    public void NpcDialogue(string content, string npcName, Sprite npcSprite)
    {
        currentDialoguePanel?.SetActive(false);
        currentDialoguePanel = npcDialoguePanel;
        npcNameText.text = npcName;
        npcImage.sprite = npcSprite;
        StartCoroutine(Dialogue(npcDialogueText, content));
    }
    public void DialogueOver()
    {
        currentDialoguePanel?.SetActive(false);
    }
    public void SkipDialogue()
    {
        currentDialogueText.text = dialogueContent;
        IsDialoguePlaying = false;
    }
    IEnumerator Dialogue(Text characterDialogueText, string content)
    {
        currentDialoguePanel.SetActive(true);
        currentDialogueText = characterDialogueText;
        dialogueContent = content;
        IsDialoguePlaying = true;
        characterDialogueText.text = string.Empty;
        foreach (char c in content)
        {
            if (IsDialoguePlaying == false) yield break;
            characterDialogueText.text += c;
            yield return new WaitForSeconds(textIntervalTime);
        }
        IsDialoguePlaying = false;
    }
}      