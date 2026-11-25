using System;
using UnityEngine;

public class CraftingTable : MonoBehaviour, IInteractable
{
    [SerializeField] private UICrafting CraftMenu;
    public event Action OnInteract;
    public event Action OnStoppingInteract;

    public ItemData Interact(Item item, out bool success)
    {
        success = false;
        CraftMenu.OpenMenu();
        return null;
    }
}
