using UnityEngine;
using UnityEngine.InputSystem;
using Yarn.Unity;
public class DialogueTrigger : MonoBehaviour
{
    public DialogueRunner dialogueRunner;

    private void Update()
    {

        if (Keyboard.current.eKey.wasPressedThisFrame) 
        {
            dialogueRunner.StartDialogue("NPC");
        }
    }
}
