using UnityEngine;
using System;

public class Soil : IInteractable
{
    private ItemData _hoeTool, _waterTool;
    private DevKit _devOnly;
    
    private bool _isPlowed;
    private bool _isDamp;
    private bool _isPlanted;

    public bool IsPlowed => _isPlowed;
    public bool IsWet => _isDamp;
    public bool IsPlanted => _isPlanted;

    public event Action OnInteract;
    public event Action OnStoppingInteract;

    public Soil (ItemData hoeTool, ItemData waterTool, DevKit devOnly)
    {
        _hoeTool = hoeTool;
        _waterTool = waterTool;
        _devOnly = devOnly;
    }

    public ItemData Interact(Item item, out bool success)
    {
        success = false;

        if (item == null)
            return null;

        if (item.FileCode == _hoeTool.FileCode && !_isPlowed)
        {
            _isPlowed = true;
            OnInteract?.Invoke();
        }
        if (item.FileCode == _waterTool.FileCode && _isPlowed && !_isDamp)
        {
            _isDamp = true;
            OnInteract?.Invoke();
        }
        if (item.FileCode.Contains("seed") && _isPlowed && !_isPlanted)
        {
            _isPlanted = true;
            success = true;
            OnInteract?.Invoke();
        }

        return null;
    }

    public void ResetSoil(Seed seed)
    {
        _devOnly.RemoveSeed(seed);
        _isPlowed = false;
        _isDamp = false;
        _isPlanted = false;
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