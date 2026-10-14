using UnityEngine;
using System;
using System.Collections;

public class Soil : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData hoeTool, waterTool;
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private Sprite normalSprite, plowedSprite, dampSprite;
    [SerializeField] private float animationDuration = 0.2f;
    private bool _isPlowed;
    private bool _isDamp;
    private bool _isPlanted;

    public event Action OnInteract;
    public event Action OnStoppingInteract;

    private void Start()
    {
        Reset();
    }

    public ItemData Interact(Item item = null)
    {
        if (item.FileCode == hoeTool.FileCode && !_isPlowed)
        {
            _isPlowed = true;
            sprite.sprite = plowedSprite;
            OnInteract?.Invoke();
            StartCoroutine(Soiling());
        }
        if (item.FileCode == waterTool.FileCode && _isPlowed && !_isDamp)
        {
            _isDamp = true;
            sprite.sprite = dampSprite;
            OnInteract?.Invoke();
            StartCoroutine(Soiling());
        }
        if (item.ItemType == ItemType.Plantable && _isPlowed && !_isPlanted)
        {
            _isPlanted = true;
            OnInteract?.Invoke();
            Instantiate(item.Prefab, transform);
            StartCoroutine(Soiling());
        }

        return null;
    }

    private IEnumerator Soiling()
    {
        yield return new WaitForSeconds(animationDuration);

        OnStoppingInteract?.Invoke();
    }

    public void Reset()
    {
        _isPlowed = false;
        _isDamp = false;
        _isPlanted = false;
        sprite.sprite = normalSprite;
    }

    public void Dry()
    {
        _isDamp = false;
        sprite.sprite = plowedSprite;
    }

    public bool IsWet() => _isDamp;
}