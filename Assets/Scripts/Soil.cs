using UnityEngine;

public class Soil : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData tool;
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private Sprite normalSprite, plowedSprite;
    private bool _isPlowed;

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
        }
    }

    public void Dry()
    {
        _isPlowed = false;
        sprite.sprite = normalSprite;
    }
}