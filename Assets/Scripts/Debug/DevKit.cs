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
    [SerializeField] private Tilemap groundTilemap;
    [SerializeField] private TileBase dirt, plowed, watered;
    [SerializeField] private ItemData hoe, scythe, watering, seed, wheat;
    [SerializeField] private List<Seed> seeds;
    [SerializeField] private GameObject rain;
    [SerializeField] private float rainChance = 0.14f;
    [SerializeField] private TimeManager timeManager;
    private List<Soil> _soils;

    IEnumerator Start()
    {
        _soils = new List<Soil>();

        yield return new WaitForSeconds(0.1f);

        inventory.AddItem(new FarmingItem(hoe));
        inventory.AddItem(new FarmingItem(scythe));
        inventory.AddItem(new FarmingItem(watering));
    }

    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {

        }

        if (Keyboard.current.iKey.wasPressedThisFrame)
        {
            inventory.AddItem(new FarmingItem(seed));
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

        Dictionary<Vector3Int, IInteractable> interactables = new Dictionary<Vector3Int, IInteractable>(interactor.Interactables);
        foreach(KeyValuePair<Vector3Int, IInteractable> i in interactables)
        {
            if (i.Value is Soil)
            {
                groundTilemap.SetTile(i.Key, plowed);
                (i.Value as Soil).Dry();

                if (!(i.Value as Soil).IsPlanted)
                {
                    (i.Value as Soil).ResetSoil(null);
                    groundTilemap.SetTile(i.Key, dirt);
                }
            }
        }

        if (Random.value < 0.14)
        {
            Rain();
        }
    }

    public void Rain()
    {
        rain.SetActive(true);
            interactor.Rain();
    }
}