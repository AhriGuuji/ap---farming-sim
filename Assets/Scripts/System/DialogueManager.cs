using UnityEngine;
using System.Collections.Generic;
using Yarn.Unity;
using System;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }
    [SerializeField] private GameObject dialogueBox;
    [SerializeField] private DialogueRunner dialogueRunner;
    private HashSet<NPC> _npcs;
    private NPC _currentNPC;
    public DialogueRunner DialogueRunner => dialogueRunner;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        if (Instance != null && Instance != this) 
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Debug.Log(name + ": Hi I started!!");

        _npcs = new();
    }

    public void RegisterNPC(NPC npc)
    {
        _npcs.Add(npc);
        npc.OnInteract += () => TurnDialogueOn(npc);
        npc.OnStoppingInteract += TurnDialogueOff;
    }

    public void UnregiserNPC(NPC npc)
    {
        _npcs.Remove(npc);
        npc.OnInteract += () => TurnDialogueOn(npc);
        npc.OnStoppingInteract -= TurnDialogueOff;
    }

    private void TurnDialogueOn(NPC npc)
    {
        dialogueBox.SetActive(true);
        _currentNPC = npc;
    }

    private void TurnDialogueOff()
    {
        dialogueBox.SetActive(false);
        _currentNPC = null;
    }

    public void ResumeDialogue()
    {
        _currentNPC?.RunDialogue();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}