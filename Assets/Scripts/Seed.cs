using System;
using NUnit.Framework;
using UnityEngine;

public class Seed : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData wheat;
    [SerializeField] private int daysToGrow;
    [SerializeField] private ItemData tool;
    [SerializeField] private Sprite[] stages;
    [SerializeField] private SpriteRenderer spriteRenderer;
    private int _dayCounter;
    private Soil _thisSoil;
    private bool _isCollectable;
    private bool _isDrop;

    public event Action OnInteract;
    public event Action OnStoppingInteract;
    private void Start()
    {
        _isCollectable = false;
        _isDrop = false;
    }

    public void PassDay()
    {
        bool isDamp = _thisSoil.IsWet();

        if (isDamp)
        {
            if (_dayCounter <= daysToGrow)
            {
                spriteRenderer.sprite = stages[_dayCounter];
            }
            if (_dayCounter == daysToGrow)
                _isCollectable = true;
        }
    }

    public ItemData Interact(Item item)
    {
        if (item.FileCode == tool.FileCode && _isCollectable)
        {
            _isDrop = true;
        }
        if (_isDrop)
        {
            return wheat;
        }

        return null;
    }
}
