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
    [SerializeField] private TileDictionary tileDict;
    [Header("Input System")]
    [SerializeField] private string inputName = "Interact";
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private PlayerMovement movement;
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

    private void Start()
    {
        _input = InputSystem.actions.FindAction(inputName);
    }

    private void Update()
    {
        HandleDirection();

        Vector3Int targetCell = tileDict.GetFacingCell(transform);
        if (targetCell != lastInteractiveCell)
            tileDict.SetHighlight(lastInteractiveCell, false);

        tileDict.SetHighlight(targetCell, true);

        lastInteractiveCell = targetCell;

        if (_input.WasPressedThisFrame())
        {
            if (GameObjectBasedInteraction())
                return;
            
            TileBasedInteraction(targetCell);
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

            if (interactable is Seed)
                if (!(interactable as Seed).IsCollectable)
                    return false;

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
        if (!tileDict.Interactables.ContainsKey(targetCell))
        {
            if (tileDict.VerifySoil(targetCell))
            {
                Soil soil = new Soil(hoe, watercan, dev);
                tileDict.Register(targetCell, soil);
                dev.AddSoil(soil);
            }
            else return;
        }

        InventorySlot item = inventory?.GetSelectedItem;
        tileDict.UpdateTile(targetCell, item?.Item, out bool didIt);
            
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

    private void OnDrawGizmos()
    {
        Gizmos.DrawSphere(interactionPoint.position, interactionRange);
        Gizmos.color = Color.pink;
        Gizmos.DrawSphere(lastInteractiveCell, 0.1f);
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