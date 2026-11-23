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
    [Header("Animation Settings")]
    [SerializeField] private Animator anim;
    [SerializeField] private float animationDuration = 0.2f;
    [SerializeField] private string lavrarAnim = "Hoe";
    [SerializeField] private string regarAnim = "Watering";
    [SerializeField] private string cutAnim = "Scythe";
    [Header("Debug Only")]
    [SerializeField] private DevKit dev;
    private InputAction _input;

    private void Start()
    {
        _input = InputSystem.actions.FindAction(inputName);
    }

    private void Update()
    {
        HandleDirection();

        //Alterar o highlight para ativar quando ação tiver disponivel e com o item especifico na mão
        Vector3Int targetCell = tileDict.GetFacingCell(transform);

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
            return;

        InventorySlot item = inventory?.GetSelectedItem;
        tileDict.UpdateTile(targetCell, item?.Item, out bool didIt);
            
        if (item != null || item?.Item != null)
            if (item.Item is ToolItem)
                PlayAnimationWithTool((item.Item as ToolItem).ToolType);

        if (item.Item != null)
            if (item.Item.ItemType.HasFlag(ItemType.Consumable) & didIt)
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
                anim.SetTrigger(lavrarAnim);
                break;
            case ToolType.WateringCan: 
                anim.SetTrigger(regarAnim);
                break;
            case ToolType.Scythe: 
                anim.SetTrigger(cutAnim);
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