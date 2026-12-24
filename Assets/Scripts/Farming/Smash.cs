using System;
using UnityEngine;

public class Smash : MonoBehaviour, IInteractable
{
    [SerializeField] private ToolData tool;
    [SerializeField] private ItemData dropItem;
    [SerializeField] private int quantityOfDrops = 1;
    [SerializeField] private int smashNeeded = 3;
    [Header("Optional")]
    [SerializeField] private Transform dropPosition;
    private int _smashCount = 0;

    public event Action OnInteract;
    public event Action OnStoppingInteract;

    public void Start()
    {
        if (DayManager.Instance != null)
            DayManager.Instance.RegisterSmash(this);
    }

    public void OnDestroy()
    {
        if (DayManager.Instance != null)
            DayManager.Instance.UnregisterSmash(this);
    }

    public ItemData Interact(Item item, out bool success)
    {
        success = false;
        if (item is not ToolItem) return null;

        success = (item as ToolItem).ToolType == tool.ToolType;

        if (success)
        {
            //OnInteract?.Invoke();
            Shake();
            _smashCount++;

            if (_smashCount >= smashNeeded)
            {
                for (int i = 0; i < quantityOfDrops; i++)
                {
                    GameObject drop = Instantiate(dropItem.Prefab, transform.position, Quaternion.identity);
                    Drop dropComponent = drop.GetComponent<Drop>(); 
                    dropComponent.EnableCollect();
                    if (dropPosition == null)
                        dropComponent.DropItem();
                    else
                        dropComponent.DropItem(dropPosition.localPosition);
                }
                gameObject.SetActive(false);
            }
        }

        return null;
    }

    private void Shake()
    {
        iTween.ShakePosition(gameObject, iTween.Hash(
            "x", 0.05f,          
            "y", 0f,             
            "time", 0.3f,
            "islocal", true
            //"oncomplete", "OnShakeComplete"
        ));
    }

    private void OnShakeComplete()
    {
        OnStoppingInteract?.Invoke();
    }
}