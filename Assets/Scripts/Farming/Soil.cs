using UnityEngine;
using System;

public class Soil : IInteractable
{
    private DevKit _devOnly;
    
    private bool _isPlowed;
    private bool _isDamp;
    private bool _isPlanted;
    private bool _hasStand;
    private bool _isFree;
    public bool IsPlowed => _isPlowed;
    public bool IsWet => _isDamp;
    public bool IsPlanted => _isPlanted;
    public bool HasStand => _hasStand;
    public bool IsFree => _isFree;

    public event Action OnInteract;
    public event Action OnStoppingInteract;

    public Soil()
    {
        _isPlowed = false;
        _isDamp = false;
        _isPlanted = false;
        _hasStand = false;
        _isFree = true;
    }

    public ItemData Interact(Item item, out bool success)
    {
        success = false;
        if (item is not ToolItem) return null;

        success = (item as ToolItem).ToolType switch
        {
            ToolType.Hoe        => TryPlow(),
            ToolType.WateringCan => TryWater(item),
            ToolType.Seed       => TryPlant(),
            ToolType.StandSeed  => TryPlantWithStand(),
            ToolType.PlantStand => TryStand(),
            _ => false
        };

        if (success) OnInteract?.Invoke();
        return null;
    }

    public void ResetSoil(Seed seed)
    {
        DayManager.Instance.UnregisterSeed(seed);
        _isPlowed = false;
        _isDamp = false;
        _isPlanted = false;
    }

    public void CollectSeed(Seed seed)
    {
        DayManager.Instance.UnregisterSeed(seed);
        _isPlanted = false;
        _isFree = true;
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

    private bool TryWater(Item item)
    {
        if (!_isPlowed || _isDamp)
            return false;

        /*if (item is not ToolItem tool || !tool.HasResource || !tool.Resource.CanSpend(10))
            return false;

        tool.Resource.SpendResource(10); FOR LATER*/
        
        _isDamp = true;
        return true;
    }

    private bool TryPlant()
    {
        if (_isPlowed && _isFree)
        {
            _isPlanted = true;
            return true;
        }
        return false;
    } 

    private bool TryPlantWithStand()
    {
        if (_isPlowed && _hasStand && _isFree)
        {
            _isPlanted = true;
            return true;
        }
        return false;
    } 

    private bool TryStand()
    {
        if (_isPlowed && !_isPlanted)
        {
            _hasStand = true;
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

    public void Occupy()
    {
        _isFree = false;
    }
}