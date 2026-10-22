using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Collections;
using DPUtils.Systems.DateTime;

public class DevKit : MonoBehaviour
{
    [Header("Inventory Cheats")]
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private ItemData hoe, scythe, watering, seed, wheat;
    [SerializeField] private List<Seed> seeds;
    [SerializeField] private List<Soil> soils;
    [SerializeField] private GameObject rain;

    IEnumerator Start()
    {
        yield return new WaitForSeconds(0.1f);

    }

    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {

        }

        if (Keyboard.current.iKey.wasPressedThisFrame)
        {
            inventory.AddItem(new FarmingItem(hoe));
            inventory.AddItem(new FarmingItem(scythe));
            inventory.AddItem(new FarmingItem(watering));
            inventory.AddItem(new FarmingItem(seed));
        }

        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            inventory.AddItem(new FarmingItem(wheat));
        }

        if (Keyboard.current.oKey.wasPressedThisFrame)
        {
            PassDay();
        }

        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            rain.SetActive(true);
            foreach(Soil soil in soils)
                if (soil.IsPlowed())
                    soil.Wet();
        }

        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            rain.SetActive(false);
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

    public void PassDay()
    {
        rain.SetActive(false);
            foreach(Seed seed in seeds)
                seed.PassDay();
            foreach(Soil soil in soils)
                if (soil.IsWet()) soil.Dry();
        //timeManager.GetDateTime.PassDay();
    }
}