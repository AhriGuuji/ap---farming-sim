using System;
using UnityEngine;

public class Well : MonoBehaviour, IInteractable
{
    [SerializeField] private float givenAmountOfWater;
    public event Action OnInteract;
    public event Action OnStoppingInteract;

    public ItemData Interact(Item item, out bool success)
    {
        success = false;
        if (item is ToolItem tool && tool.ToolType == ToolType.WateringCan && tool.HasResource)
        {
            tool.Resource.RestoreResource(givenAmountOfWater);
            success = true;
        }
        return null;
    }
}
