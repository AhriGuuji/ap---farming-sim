using UnityEngine;
using System;
using System.Collections;

public class Soil : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData tool;
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private Sprite normalSprite, plowedSprite;
    [SerializeField] private float animationDuration = 0.2f;
    private bool _isPlowed;
    private bool _isDamp;
    private bool _isPlanted;

    public event Action OnInteract;
    public event Action OnStoppingInteract;

    private void Start()
    {
        Dry();
    }

    public void Interact(Item item = null)
    {
        if (item.FileCode == tool.FileCode && !_isPlowed)
        {
            _isPlowed = true;
            sprite.sprite = plowedSprite;
            OnInteract?.Invoke();
            StartCoroutine(Plowned());
        }
    }

    private IEnumerator Plowned()
    {
        yield return new WaitForSeconds(animationDuration);

        OnStoppingInteract?.Invoke();
    }

    public void Dry()
    {
        _isPlowed = false;
        _isDamp = false;
        _isPlanted = false;
        sprite.sprite = normalSprite;
    }
}