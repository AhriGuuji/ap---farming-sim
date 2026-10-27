using System;
using System.Linq;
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
        bool isDamp = _thisSoil.IsWet;
        Debug.Log("Day: " + _dayCounter);

        if (isDamp)
        {
            if (_dayCounter <= daysToGrow)
            {
                spriteRenderer.sprite = stages[Mathf.Clamp(_dayCounter, 0, daysToGrow)];
            }
            if (_dayCounter >= daysToGrow)
                _isCollectable = true;

            _thisSoil.Dry();
            _dayCounter++;
        }
    }

    public ItemData Interact(Item item, out bool success)
    {
        success = false;
        
        if (item.FileCode == tool.FileCode && _isCollectable)
        {
            _isDrop = true;
            spriteRenderer.sprite = stages[stages.Count()-1];
        }
        if (_isDrop)
        {
            _thisSoil.ResetSoil(this);
            Destroy(gameObject);
            _dayCounter = 0;
            return wheat;
        }

        return null;
    }

    public ItemData Interact(Item item)
    {
        throw new NotImplementedException();
    }

    public void SetSoil(Soil soil)
    {
        _thisSoil = soil;
    }
}
