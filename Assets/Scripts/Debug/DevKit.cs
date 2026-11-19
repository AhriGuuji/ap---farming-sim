using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Collections;
using DPUtils.Systems.DateTime;
using UnityEngine.Tilemaps;

public class DevKit : MonoBehaviour
{
    [Header("Inventory Cheats")]
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private Interactor interactor;
    [SerializeField] private TileDictionary tiles;
    [SerializeField] private ToolData hoe, scythe, watering, seed, axe;
    [SerializeField] private ItemData wheat;
    [SerializeField] private List<Seed> seeds;
    [SerializeField] private GameObject rain;
    [SerializeField] private float rainChance = 0.14f;
    [SerializeField] private TimeManager timeManager;
    private List<Soil> _soils;

    IEnumerator Start()
    {
        _soils = new List<Soil>();

        yield return new WaitForSeconds(0.1f);

        inventory.AddItem(new ToolItem(hoe));
        inventory.AddItem(new ToolItem(scythe));
        inventory.AddItem(new ToolItem(watering));
        inventory.AddItem(new ToolItem(axe));
    }

    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {

        }

        if (Keyboard.current.iKey.wasPressedThisFrame)
        {
            inventory.AddItem(new ToolItem(seed));
        }

        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            inventory.AddItem(new FarmingItem(wheat));
        }

        if (Keyboard.current.oKey.wasPressedThisFrame)
        {
            PassDay();
            timeManager.SkipDay();
        }

        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            Rain();
        }

        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            rain.SetActive(false);
        }

        if(timeManager.GetDateTime.HasDayChanged)
        {
            PassDay();
            timeManager.DayAlreadyChanged();
        }
    }

    public void AddSeed(Seed seed)
    {
        seeds.Add(seed);
    }

    public void RemoveSeed(Seed seed)
    {
        seeds.Remove(seed);
    }

    public void AddSoil(Soil soil)
    {
        _soils.Add(soil);
    }

    public void RemoveSoil(Soil soil)
    {
        _soils.Remove(soil);
    }

    public void PassDay()
    {
        rain.SetActive(false);
        foreach(Seed seed in seeds)
            seed.PassDay();

        tiles.Dry();

        if (Random.value < 0.14)
        {
            Rain();
        }
    }

    public void Rain()
    {
        rain.SetActive(true);
        tiles.Rain();
    }
}