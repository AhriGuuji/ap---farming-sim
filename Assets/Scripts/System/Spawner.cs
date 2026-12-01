using System;
using UnityEngine;

public class Spawner : MonoBehaviour, IInteractable
{
    [SerializeField] private Spawn origin;

    public event Action OnInteract;
    public event Action OnStoppingInteract;

    public ItemData Interact(Item item, out bool success)
    {
        success = true;
        origin.OpenMenu();
        return null;
    }
}
