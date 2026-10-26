using System;

public interface IInteractable
{
    public ItemData Interact(Item item, out bool success);
    public ItemData Interact(Item item);
    public event Action OnInteract;
    public event Action OnStoppingInteract;
}