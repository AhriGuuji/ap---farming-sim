using System;

public interface IInteractable
{
    public ItemData Interact(Item item = null);

    public event Action OnInteract;
    public event Action OnStoppingInteract;
}