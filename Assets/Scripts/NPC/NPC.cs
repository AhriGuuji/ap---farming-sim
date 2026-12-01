using UnityEngine;
using Yarn.Unity;
using System;

public class NPC : MonoBehaviour, IInteractable
{
    [SerializeField] private DialogueRunner dialogueRunner;
    public event Action OnInteract;
    public event Action OnStoppingInteract;

    private void Start()
    {
        DialogueManager.Instance.RegisterNPC(this);
        dialogueRunner.onDialogueComplete.AddListener(EndingChat);
    }

    private void OnDestroy()
    {
        DialogueManager.Instance.UnregiserNPC(this);
        dialogueRunner.onDialogueComplete.RemoveListener(EndingChat);
    }

    public ItemData Interact(Item item, out bool success)
    {
        success = false;
        if (!dialogueRunner.IsDialogueRunning)
        {
            OnInteract?.Invoke();
            RunDialogue();
        }
        return null;
    }

    private void EndingChat()
    {
        OnStoppingInteract?.Invoke();
    }

    public void RunDialogue()
    {
        dialogueRunner.StartDialogue("NPC");
    }
}
