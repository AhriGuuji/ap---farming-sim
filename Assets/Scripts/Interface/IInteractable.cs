using System;

public interface IInteractable
{
    public ItemData Interact(Item item, out bool success);
    public event Action OnInteract;
    public event Action OnStoppingInteract;
}