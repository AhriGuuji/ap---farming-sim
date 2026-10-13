using UnityEngine;
using UnityEngine.InputSystem;

public class Interactor : MonoBehaviour
{
    [Header("Input System")]
    [SerializeField] private string inputName = "Interact";
    [SerializeField] private PlayerInventory inventory;
    private InputAction _input;

    private void Start()
    {
        _input = InputSystem.actions.FindAction(inputName);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (_input.WasPressedThisFrame())
            if (other.TryGetComponent(out IInteractable interactable))
            {
                interactable.Interact(inventory?.GetSelectedItem);
            }
    }
}
