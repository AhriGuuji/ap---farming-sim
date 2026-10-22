using UnityEngine;
using UnityEngine.InputSystem;

public class Interactor : MonoBehaviour
{
    [Header("Input System")]
    [SerializeField] private string inputName = "Interact";
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private TopDownMovement movement;
    [Header("Animation Settings")]
    [SerializeField] private Animator anim;
    [SerializeField] private string lavrarAnim = "Hoe";
    [SerializeField] private string regarAnim = "Watering";
    [SerializeField] private string cutAnim = "Scythe";
    private Collider2D _lastTarget;
    private InputAction _input;

    private void Start()
    {
        _input = InputSystem.actions.FindAction(inputName);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var interactable = other.GetComponent<IInteractable>();

        if (interactable == null || movement == null) return;
        //if (_lastTarget != null) return;

        _lastTarget = other;

        interactable.ShowHighlight();
        interactable.OnInteract += movement.StartTask;
        interactable.OnStoppingInteract += movement.QuitTask;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        other.TryGetComponent(out IInteractable interactable);

        if(_lastTarget != other)
        {
            interactable.HideHighlight();
        } 

        if (_input.WasPressedThisFrame())
        {
            if (interactable != null && other == _lastTarget)
            {
                InventorySlot item = inventory?.GetSelectedItem;
                ItemData returning = interactable.Interact(item?.Item, out bool success);
                if (item.Item.ItemType.HasFlag(ItemType.Consumable) & success)
                {
                    item.DecrementQuantity();

                    if (item.Count <= 0)
                        item.Clear();

                    inventory.RemoveItem();
                }
                if (returning != null)
                    inventory.AddItem(new FarmingItem(returning));

                if (item.Item.FileCode == "hoe") anim.SetTrigger(lavrarAnim);
                if (item.Item.FileCode == "watering") anim.SetTrigger(regarAnim);
                if (item.Item.FileCode == "scythe") anim.SetTrigger(cutAnim);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.TryGetComponent(out IInteractable interactable))
        {
            interactable.HideHighlight();
            interactable.OnInteract -= movement.StartTask;
            interactable.OnStoppingInteract -= movement.QuitTask;
            if(other == _lastTarget)
                _lastTarget = null;
        }
    }
}
