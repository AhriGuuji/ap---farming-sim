using UnityEngine;
using Yarn.Unity;
using System;

public class NPC : MonoBehaviour, IInteractable
{
    [SerializeField] private DialogueRunner dialogueRunner;
    public event Action OnInteract;
    public event Action OnStoppingInteract;

    public ItemData Interact(Item item)
    {
        dialogueRunner.StartDialogue("NPC");
        OnInteract?.Invoke();
        dialogueRunner.onDialogueComplete.AddListener(EndingChat);
        return null;
    }

    private void EndingChat()
    {
        OnStoppingInteract?.Invoke();
        dialogueRunner.onDialogueComplete.RemoveListener(EndingChat);
    }

    public void ShowHighlight()
    {
    }

    public void HideHighlight()
    {
    }
}
