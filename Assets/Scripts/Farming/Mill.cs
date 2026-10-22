using System;
using UnityEngine;
using System.Collections;

public class Mill : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData wheat, flour;
    [SerializeField] private float animationDuration = 0.5f;
    [SerializeField] private GameObject highlight;
    public event Action OnInteract;
    public event Action OnStoppingInteract;

    public void HideHighlight()
    {
        highlight.SetActive(false);
    }

    public ItemData Interact(Item item, out bool success)
    {
        if (item?.FileCode == wheat.FileCode)
        {
            OnInteract?.Invoke();
            StartCoroutine(Crafting());
            success = true;
            return flour;
        }

        success = false;
        return null;
    }

    private IEnumerator Crafting()
    {
        yield return new WaitForSeconds(animationDuration);

        OnStoppingInteract?.Invoke();
    }

    public void ShowHighlight()
    {
        highlight.SetActive(true);
    }
}