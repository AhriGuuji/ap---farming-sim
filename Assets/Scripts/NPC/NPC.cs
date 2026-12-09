using UnityEngine;
using System;

public class NPC : MonoBehaviour, IInteractable
{
    [SerializeField] private NPCData nPCData;
    public event Action OnInteract;
    public event Action OnStoppingInteract;
    private Relationship relationship;

    private void Start()
    {
        relationship = new Relationship(nPCData);
        DialogueManager.Instance.RegisterNPC(this);
        DialogueManager.Instance.DialogueRunner.onDialogueComplete.AddListener(EndingChat);
    }

    private void OnDestroy()
    {
        DialogueManager.Instance.UnregiserNPC(this);
        DialogueManager.Instance.DialogueRunner.onDialogueComplete.RemoveListener(EndingChat);
    }

    public ItemData Interact(Item item, out bool success)
    {
        success = false;
        if (!DialogueManager.Instance.DialogueRunner.IsDialogueRunning)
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
        DialogueManager.Instance.DialogueRunner.StartDialogue(nPCData.Name);
    }
}
