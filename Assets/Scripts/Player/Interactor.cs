using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using System.Collections;
using Unity.Mathematics;
using System;

public class Interactor : MonoBehaviour
{
    [Header("TileMap Settings")]
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private Tilemap interactiveMap;
    [SerializeField] private Tile soil;
    [SerializeField] private Tile plowed;
    [SerializeField] private Tile wattered;
    [SerializeField] private Tile highlight;
    [Header("Input System")]
    [SerializeField] private string inputName = "Interact";
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private TopDownMovement movement;
    [SerializeField] private Transform interactionPoint;
    [SerializeField] private float interactionRange;
    [SerializeField] private LayerMask interactionLayer;
    [Header("Tools")]
    [SerializeField] private ItemData hoe;
    [SerializeField] private ItemData watercan;
    [SerializeField] private ItemData scythe;
    [Header("Animation Settings")]
    [SerializeField] private Animator anim;
    [SerializeField] private float animationDuration = 0.2f;
    [SerializeField] private string lavrarAnim = "Hoe";
    [SerializeField] private string regarAnim = "Watering";
    [SerializeField] private string cutAnim = "Scythe";
    [Header("Debug Only")]
    [SerializeField] private DevKit dev;
    private Collider2D _lastTarget;
    private InputAction _input;
    private Vector3Int lastInteractiveCell;

    private Dictionary<Vector3Int, IInteractable> interactables = new();
    public Dictionary<Vector3Int, IInteractable> Interactables => interactables;

    public void Register(Vector3Int cell, IInteractable target) => interactables[cell] = target;
    public void Unregister(Vector3Int cell) => interactables.Remove(cell);

    private void Start()
    {
        _input = InputSystem.actions.FindAction(inputName);
    }

    private void Update()
    {
        Vector3Int targetCell = GetFacingCell(transform.position);
        if (targetCell != lastInteractiveCell)
            interactiveMap.SetTile(lastInteractiveCell, null);

        interactiveMap.SetTile(targetCell, highlight);

        lastInteractiveCell = targetCell;

        if (_input.WasPressedThisFrame())
        {
            if (GameObjectBasedInteraction())
                return;

            TileBasedInteraction(targetCell);
        }
    }

    private bool GameObjectBasedInteraction()
    {
        Collider2D hit = Physics2D.OverlapCircle(interactionPoint.position, interactionRange, interactionLayer);
        
        if (hit != null && hit.TryGetComponent(out IInteractable interactable))
        {
            interactable.OnInteract += movement.StartTask;
            interactable.OnStoppingInteract += movement.QuitTask;
            interactable.OnInteract += Deactivate;
            interactable.OnStoppingInteract += Activate;
            bool didIt = false;
            InventorySlot item = inventory?.GetSelectedItem;
            ItemData returning = interactable.Interact(item?.Item, out didIt);

            if (item.Item != null)
                if (item.Item.ItemType.HasFlag(ItemType.Consumable) & didIt)
                    {
                        item.DecrementQuantity();

                        if (item.Count <= 0)
                            item.Clear();

                        inventory.RemoveItem();
                    }
            if (returning != null)
                inventory.AddItem(new FarmingItem(returning));
            
            return true;
        }

        return false;
    }

    private void TileBasedInteraction(Vector3Int targetCell)
    {
        if (!interactables.ContainsKey(targetCell))
            {
                if (soil == tilemap.GetTile(targetCell))
                {
                    Soil soil = new Soil(hoe, watercan, dev);
                    Register(targetCell, soil);
                    dev.AddSoil(soil);
                }
            }
            
            IInteractable interactable = interactables[targetCell];
            bool didIt = false;

            InventorySlot item = inventory?.GetSelectedItem;
            ItemData returning = interactable.Interact(item?.Item, out didIt);

            if (interactable is Soil)
            {
                if ((interactable as Soil).IsPlowed & !(interactable as Soil).IsWet)
                {
                    tilemap.SetTile(targetCell, plowed);
                }
                else if ((interactable as Soil).IsWet)
                {
                    tilemap.SetTile(targetCell, wattered);
                }

                if ((interactable as Soil).IsPlowed & (interactable as Soil).IsPlanted & didIt)
                {
                    GameObject go = Instantiate(item.Item.Prefab, tilemap.GetCellCenterWorld(targetCell), quaternion.identity);
                    Seed seed = go.GetComponent<Seed>();
                    dev.AddSeed(seed);
                    seed.SetSoil(interactable as Soil);
                }
            }
            
            if (item != null || item?.Item != null)
                PlayAnimationWithTool(item.Item.FileCode);

            if (item.Item != null)
                if (item.Item.ItemType.HasFlag(ItemType.Consumable) & didIt)
                    {
                        item.DecrementQuantity();

                        if (item.Count <= 0)
                            item.Clear();

                        inventory.RemoveItem();
                    }
            if (returning != null)
                inventory.AddItem(new FarmingItem(returning));
    }

    private void PlayAnimationWithTool(string toolFileCode)
    {
        if (toolFileCode == null)
            return; 
        
        switch (toolFileCode)
        {
            case "hoe": 
                anim.SetTrigger(lavrarAnim);
                break;
            case "watering": 
                anim.SetTrigger(regarAnim);
                break;
            case "scythe": 
                anim.SetTrigger(cutAnim);
                break;
            default:
                break;
        }

        StartCoroutine(WaitAnimation());
    }

    private IEnumerator WaitAnimation()
    {
        movement.StartTask();

        yield return new WaitForSeconds(animationDuration);

        movement.QuitTask();
    }

    // Get the cell the player is facing (taking the four-direction case as example)
    private Vector3Int GetFacingCell(Vector3 playerWorldPos)
    {
        // Add an offset of half a cell to ensure correct cell alignment
        Vector3 targetWorldPos = playerWorldPos + -transform.up * 0.5f;
        return interactiveMap.WorldToCell(targetWorldPos);
    }

    public void Rain()
    {
        foreach(KeyValuePair<Vector3Int, IInteractable> soil in interactables)
        {
            if (soil.Value is Soil)
            {
                if ((soil.Value as Soil).IsPlowed & !(soil.Value as Soil).IsWet)
                {
                    (soil.Value as Soil).Wet();
                    tilemap.SetTile(soil.Key, wattered);
                }
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawSphere(interactionPoint.position, interactionRange);
    }

    private void Activate()
    {
        enabled = true;
    }

    private void Deactivate()
    {
        enabled = false;
    }
}   
    /*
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
*/