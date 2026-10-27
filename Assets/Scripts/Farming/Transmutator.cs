using System;
using UnityEngine;
using System.Collections;

public class Transmutator : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData from, to;
    [SerializeField] private float animationDuration = 0.5f;
    [SerializeField] private GameObject highlight;
    public event Action OnInteract;
    public event Action OnStoppingInteract;

    public ItemData Interact(Item item, out bool success)
    {
        if (item?.FileCode == from.FileCode)
        {
            OnInteract?.Invoke();
            StartCoroutine(Crafting());
            success = true;
            return to;
        }

        success = false;
        return null;
    }

    private IEnumerator Crafting()
    {
        yield return new WaitForSeconds(animationDuration);

        OnStoppingInteract?.Invoke();

        OnInteract = null;
        OnStoppingInteract = null;
    }
}