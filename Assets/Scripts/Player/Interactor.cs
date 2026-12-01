using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.EventSystems;

public class Interactor : MonoBehaviour, IPausable
{
    [Header("Detector")]
    [SerializeField] private InteractorDetector detector;
    [Header("Input System")]
    [SerializeField] private string inputName = "Interact";
    [SerializeField] private string inputMouseName = "InteractMouse";
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private PlayerMovement movement;
    [Header("Animation Settings")]
    [SerializeField] private Animator animator;
    [SerializeField] private float animationDuration = 0.2f;
    [SerializeField] private string lavrarAnim = "Hoe";
    [SerializeField] private string regarAnim = "Watering";
    [SerializeField] private string cutAnim = "Scythe";
    private InputAction _input;
    private InputAction _mouseInput;
    private bool _isPaused;

    private void Start()
    {
        if (PauseManager.Instance != null)
            PauseManager.Instance.Register(this);
        
        _input = InputSystem.actions.FindAction(inputName);
        _mouseInput = InputSystem.actions.FindAction(inputMouseName);
        _isPaused = false;
    }

    private void Update()
    {
        if (_isPaused) return;

        HandleDirection();
        if (_input.WasPressedThisFrame() || _mouseInput.WasPressedThisFrame() && !EventSystem.current.IsPointerOverGameObject())
        {
            if (GameObjectBasedInteraction())
                return;
            
            TileBasedInteraction();
        }
    }

    private void HandleDirection()
    {
        float? angle = movement.FacingAngle();
        if (angle != null)
            transform.rotation = Quaternion.Euler(0f, 0f, (float)angle);
    }

    private bool GameObjectBasedInteraction()
    {        
        if (detector.Target != null)
        {
            detector.Target.OnInteract += movement.StartTask;
            detector.Target.OnStoppingInteract += movement.QuitTask;
            detector.Target.OnInteract += Deactivate;
            detector.Target.OnStoppingInteract += () => Activate(detector.Target);
            bool didIt = false;
            InventorySlot item = inventory?.GetSelectedItem;
            ItemData returning = detector.Target.Interact(item?.Item, out didIt);

            if (detector.Target is Seed seed &&!seed.IsCollectable)
                return false;

            if (item?.Item != null)
                if (item.Item.ItemType.HasFlag(ItemType.Consumable) && didIt)
                    {
                        item.DecrementQuantity();

                        if (item.Count <= 0)
                            item.Clear();

                        inventory.RemoveItem();
                    }
            if (returning != null)
                inventory.TryAddItem(returning);
            
            return true;
        }

        return false;
    }

    private void TileBasedInteraction()
    {
        InventorySlot item = inventory?.GetSelectedItem;
        detector.ChangeTile(item?.Item, out bool didIt);
            
        if (item?.Item is ToolItem tool)
            PlayAnimationWithTool(tool.ToolType);

        if (item?.Item != null)
            if (item.Item.ItemType.HasFlag(ItemType.Consumable) && didIt)
            {
                item.DecrementQuantity();

                if (item.Count <= 0)
                    item.Clear();

                inventory.RemoveItem();
            }
    }

    private void PlayAnimationWithTool(ToolType tool)
    {   
        switch (tool)
        {
            case ToolType.Hoe: 
                animator.SetTrigger(lavrarAnim);
                break;
            case ToolType.WateringCan: 
                animator.SetTrigger(regarAnim);
                break;
            case ToolType.Scythe: 
                animator.SetTrigger(cutAnim);
                break;
            default:
                return;
        }

        StartCoroutine(WaitAnimation());
    }

    private IEnumerator WaitAnimation()
    {
        movement.StartTask();

        yield return new WaitForSeconds(animationDuration);

        movement.QuitTask();
    }

    private void Activate(IInteractable interactable)
    {
        enabled = true;
        interactable.OnInteract -= movement.StartTask;
        interactable.OnStoppingInteract -= movement.QuitTask;
        interactable.OnInteract -= Deactivate;
        interactable.OnStoppingInteract -= () => Activate(interactable);
    }

    private void Deactivate()
    {
        enabled = false;
    }

    public void Pause()
    {
        _isPaused = true;
        animator.speed = 0;
    }

    public void Resume()
    {
        _isPaused = false;
        animator.speed = 1;
    }

    private void OnDestroy()
    {
        PauseManager.Instance.Unregister(this);
    }
}   