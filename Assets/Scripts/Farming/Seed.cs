using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class Seed : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData product;
    [SerializeField] private int daysToGrow;
    [SerializeField] private int daysToDie;
    [SerializeField] private ToolData tool;
    [SerializeField] private Sprite[] stages;
    [SerializeField] private Sprite[] deathStages;
    [SerializeField] private SpriteRenderer spriteRenderer;
    private int _dayCounter;
    private int _dieCounter;
    private Soil _thisSoil;
    private bool _isCollectable;
    private bool _isDead;
    private bool _isDrop;
    public bool IsCollectable => _isCollectable;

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

        if (_isDead) Die();

        if (isDamp)
        {
            if (_dayCounter <= daysToGrow)
            {
                spriteRenderer.sprite = stages[Mathf.Min(Mathf.FloorToInt((float)_dayCounter / daysToGrow * 3), 2)];
            }
            if (_dayCounter >= daysToGrow)
                _isCollectable = true;

            _thisSoil.Dry();
            _dayCounter++;
            _dieCounter = 0;
        }
        else
        {
            _dieCounter++;

            if (_dieCounter >= daysToDie)
            {
                spriteRenderer.sprite = deathStages[Mathf.Min(Mathf.FloorToInt((float)_dayCounter / daysToGrow * 3), 2)];
                _isDead = true;
            }
        }
    }

    public ItemData Interact(Item item, out bool success)
    {
        success = false;
        
        if (item.FileCode == tool.FileCode && _isCollectable)
        {
            _isDrop = true;
            spriteRenderer.sprite = stages[stages.Count()];
        }
        if (item.FileCode == tool.FileCode && _isDead)
        {
            Die();
        }
        if (_isDrop)
        {
            _thisSoil.CollectSeed();
            Destroy(gameObject);
            _dayCounter = 0;
            return product;
        }

        return null;
    }

    private void Die()
    {
        _thisSoil.CollectSeed();
        Destroy(gameObject);
    }

    public void SetSoil(Soil soil)
    {
        _thisSoil = soil;
    }
}
