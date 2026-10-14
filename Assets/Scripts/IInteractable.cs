using System;

public interface IInteractable
{
    public void Interact(Item item = null);

    public event Action OnInteract;
    public event Action OnStoppingInteract;
}