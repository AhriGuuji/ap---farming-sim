using UnityEngine;
using UnityEngine.InputSystem;

public class Interactor : MonoBehaviour
{
    [Header("Input System")]
    [SerializeField] private string inputName = "Interact";
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private TopDownMovement movement;
    private InputAction _input;

    private void Start()
    {
        _input = InputSystem.actions.FindAction(inputName);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var interactable = other.GetComponent<IInteractable>();

        if (interactable == null || movement == null) return;

        interactable.OnInteract += movement.StartTask;
        interactable.OnStoppingInteract += movement.QuitTask;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (_input.WasPressedThisFrame())
            if (other.TryGetComponent(out IInteractable interactable))
            {
                ItemData returning = interactable.Interact(inventory?.GetSelectedItem);
                if (returning != null)
                    inventory.AddItem(new FarmingItem(returning));
            }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out IInteractable interactable))
        {
            interactable.OnInteract -= movement.StartTask;
            interactable.OnStoppingInteract -= movement.QuitTask;
        }
    }
}
