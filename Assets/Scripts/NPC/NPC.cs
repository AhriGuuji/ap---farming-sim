using UnityEngine;
using Yarn.Unity;
using System;

public class NPC : MonoBehaviour, IInteractable
{
    [SerializeField] private DialogueRunner dialogueRunner;
    public event Action OnInteract;
    public event Action OnStoppingInteract;

    public ItemData Interact(Item item, out bool success)
    {
        success = false;
        dialogueRunner.StartDialogue("NPC");
        OnInteract?.Invoke();
        return null;
    }

    [YarnCommand("endchat")]
    public void EndingChat()
    {
        OnStoppingInteract?.Invoke();
    }

    public void ShowHighlight()
    {
    }

    public void HideHighlight()
    {
    }
}
