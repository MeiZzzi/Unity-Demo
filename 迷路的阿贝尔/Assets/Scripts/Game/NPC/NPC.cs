using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class NPC : MonoBehaviour
{
    private SpriteRenderer sprite;
    private GameObject InteractiveButton;
    private bool isFlipX;
    private bool isDialogue;
    public Dialogue dialogue;
    public List<TextAsset> dialogueTxtFiles;
    private int index;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        InteractiveButton = transform.Find("InteractiveButton").gameObject;
        InteractiveButton.SetActive(false);
        isFlipX = false;
        isDialogue = false;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        InteractiveButton.SetActive(true);
        PlayerInputManager.Instance.PlayerEnterNPCRange();
        EventManager.AddEventListener(EventName.PlayerInteract, BeingInteractedWithPlayer);
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        InteractiveButton.SetActive(false);
        PlayerInputManager.Instance.PlayeLeaveNPCRange();
        EventManager.RemoveEventListener(EventName.PlayerInteract, BeingInteractedWithPlayer);
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.transform.position.x <= transform.position.x)
        {
            if (!isFlipX)
            {
                sprite.flipX = true;
                isFlipX = true;
            }
        }
        else
        {
            if (isFlipX)
            {
                sprite.flipX = false;
                isFlipX = false;
            }
        }
    }

    public void BeingInteractedWithPlayer()
    {
        if (dialogue != null && !isDialogue)
        {
            dialogue.CallDialogue(dialogueTxtFiles[index]);
            isDialogue = true;
            index++;
            if (index >= dialogueTxtFiles.Count)
            {
                index = dialogueTxtFiles.Count - 1;
            }
            dialogue.OnDialogueOver += delegate () { isDialogue = false; };// NpcBehavior(); };
        }
        //else NpcBehavior();
    }

    public void NpcBehavior()
    {
        return;
        GameUIManager.Instance.DisplayPanel(PanelType.WitchPanel);
    }
}