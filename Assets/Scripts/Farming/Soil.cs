using UnityEngine;
using System;

public class Soil : IInteractable
{
    private DevKit _devOnly;
    
    private bool _isPlowed;
    private bool _isDamp;
    private bool _isPlanted;

    public bool IsPlowed => _isPlowed;
    public bool IsWet => _isDamp;
    public bool IsPlanted => _isPlanted;

    public event Action OnInteract;
    public event Action OnStoppingInteract;

    public Soil (DevKit devOnly)
    {
        _devOnly = devOnly;
    }

    public ItemData Interact(Item item, out bool success)
    {
        success = false;
        if (item is not ToolItem) return null;

        success = (item as ToolItem).ToolType switch
        {
            ToolType.Hoe        => TryPlow(),
            ToolType.WateringCan => TryWater(),
            ToolType.Seed       => TryPlant(),
            _ => false
        };

        if (success) OnInteract?.Invoke();
        return null;
    }

    public void ResetSoil(Seed seed)
    {
        _devOnly.RemoveSeed(seed);
        _isPlowed = false;
        _isDamp = false;
        _isPlanted = false;
    }

    public void CollectSeed(Seed seed)
    {
        _devOnly.RemoveSeed(seed);
        _isPlanted = false;
    }

    private bool TryPlow()
    {
        if (!_isPlowed)
        {
            _isPlowed = true;
            return true;
        }   
        return false;
    }

    private bool TryWater()
    {
        if (_isPlowed && !_isDamp)
        {
            _isDamp = true;
            return true;
        }
        return false;
    }

    private bool TryPlant()
    {
        if (_isPlowed)
        {
            _isPlanted = true;
            return true;
        }
        return false;
    } 

    public void Dry()
    {
        _isDamp = false;
    }

    public void Wet()
    {
        _isDamp = true;
    }
}