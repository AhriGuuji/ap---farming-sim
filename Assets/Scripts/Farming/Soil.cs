using UnityEngine;
using System;
using System.Collections;
using UnityEngine.Tilemaps;

public class Soil : IInteractable
{
    [SerializeField] private ItemData hoeTool, waterTool;
    [SerializeField] private float animationDuration = 0.2f;
    [SerializeField] private DevKit devOnly;
    private bool _isPlowed;
    private bool _isDamp;
    private bool _isPlanted;

    public event Action OnInteract;
    public event Action OnStoppingInteract;

    public Soil (ItemData hoeTool, ItemData waterTool, DevKit devOnly)
    {
        this.hoeTool = hoeTool;
        this.waterTool = waterTool;
        this.devOnly = devOnly;
    }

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
            OnInteract?.Invoke();
        }
        if (item.FileCode == waterTool.FileCode && _isPlowed && !_isDamp)
        {
            _isDamp = true;
            OnInteract?.Invoke();
        }
        if (item.FileCode.Contains("seed") && _isPlowed)
        {
            _isPlanted = true;
            success = true;
            OnInteract?.Invoke();
        }

        return null;
    }

    public ItemData Interact(Item item)
    {
        throw new NotImplementedException();
    }

    public void ResetSoil(Seed seed)
    {
        devOnly.RemoveSeed(seed);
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

    public bool IsPlowed => _isPlowed;
    public bool IsWet => _isDamp;
    public bool IsPlanted => _isPlanted;
}