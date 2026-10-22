using UnityEngine;
using System;
using System.Collections;

public class Soil : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData hoeTool, waterTool;
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private Sprite normalSprite, plowedSprite, dampSprite;
    [SerializeField] private GameObject highlightedSprite;
    [SerializeField] private float animationDuration = 0.2f;
    [SerializeField] private DevKit devOnly;
    private bool _isPlowed;
    private bool _isDamp;
    private bool _isPlanted;

    public event Action OnInteract;
    public event Action OnStoppingInteract;

    private void Start()
    {
        ResetSoil(null);
    }

    public ItemData Interact(Item item, out bool success)
    {
        success = false;
        if (item == null)
            return null;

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
        if (item.ItemType.HasFlag(ItemType.Plantable) && _isPlowed && !_isPlanted)
        {
            success = true;
            _isPlanted = true;
            OnInteract?.Invoke();
            GameObject go = Instantiate(item.Prefab, transform);
            Seed seed = go.GetComponent<Seed>();
            seed.SetSoil(this);
            devOnly.AddSeed(seed);
            StartCoroutine(Soiling());
        }

        return null;
    }

    private IEnumerator Soiling()
    {
        yield return new WaitForSeconds(animationDuration);

        OnStoppingInteract?.Invoke();
    }

    public void ResetSoil(Seed seed)
    {
        devOnly.RemoveSeed(seed);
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

    public void Wet()
    {
        _isDamp = true;
        sprite.sprite = dampSprite;
    }

    public bool IsPlowed() => _isPlowed;
    public bool IsWet() => _isDamp;

    public void ShowHighlight()
    {
        highlightedSprite.SetActive(true);
        Debug.Log("is light up");
    }

    public void HideHighlight()
    {
        highlightedSprite.SetActive(false);
    }
}