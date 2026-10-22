using System;

public interface IInteractable
{
    public ItemData Interact(Item item, out bool success);
    public void ShowHighlight();
    public void HideHighlight();
    public event Action OnInteract;
    public event Action OnStoppingInteract;
}