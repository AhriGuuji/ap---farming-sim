using System;
using System.Collections.Generic;
using DPUtils.Systems.DateTime;
using UnityEngine;

public class DayManager : MonoBehaviour
{
    public static DayManager Instance { get; private set; }

    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private UIEndDay endDayMenu;
    [SerializeField] private Spawn spawn;
    [Header("Farming Settings")]
    [SerializeField] private GameObject rain;
    [Range(0,1)] 
    [SerializeField] private float rainChance;
    [SerializeField] private HashSet<Seed> seeds;
    [SerializeField] private List<Smash> smashes;
    [SerializeField] private TileDictionary tiles;

    public bool DayChanged { get; private set; }

    public event Action OnDayEnd;

    private Day _currentDay;
    private int _currentMoney;
    private int _currentProfit;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        if (Instance != null && Instance != this) 
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        seeds = new HashSet<Seed>();
        smashes = new List<Smash>();

        Debug.Log(name + ": Hi I started!!");
    }

    private void Start()
    {
        TimeManager.OnDayChanged += EndDay;
        playerInventory.Wallet.OnMoneyChange += UpdateProfit;
        endDayMenu.OnMenuChange += StartNewDay;

        StartNewDay();
    }

    private void OnDestroy()
        {
            TimeManager.OnDayChanged -= EndDay;

            if (playerInventory != null)
                playerInventory.Wallet.OnMoneyChange -= UpdateProfit;

            if (endDayMenu != null)
                endDayMenu.OnMenuChange -= StartNewDay;

            if (Instance == this) Instance = null;
        }

    private void StartNewDay()
    {
        if (endDayMenu.IsActive) return;

        if (playerInventory != null)
            spawn.SpawnTarget(playerInventory.transform);
        foreach (Smash smash in smashes)
            smash.gameObject.SetActive(true);

        PassDay();
        DayChanged = false;

        _currentDay = new Day(0,0);
        _currentMoney = playerInventory.Wallet.Money;
    }

    public void EndDay()
    {
        OnDayEnd?.Invoke();

        DayChanged = true;
        endDayMenu.ChangeProfitText(_currentDay.ProfitToString() + "J");
        endDayMenu.ChangePlatesServedText(_currentDay.FoodServedToString() + "!");

        endDayMenu.OpenMenu();
    }

    private void UpdateProfit()
    {
        int money = playerInventory.Wallet.Money;
        int delta = money - _currentMoney;
        _currentMoney = money;

        if (delta == 0) return;

        _currentDay.GainProfit(delta);
    }

    private void PassDay()
    {
        rain.SetActive(false);
        foreach(Seed seed in seeds)
            seed.PassDay();

        tiles.Dry();

        if (UnityEngine.Random.value < rainChance)
        {
            Rain();
        }
    }

    private void Rain()
    {
        rain.SetActive(true);
        tiles.Rain();
    }

    public void RegisterSeed(Seed seed)
    {
        seeds.Add(seed);
    }

    public void UnregisterSeed(Seed seed)
    {
        seeds.Remove(seed);
    }

    public void RegisterSmash(Smash smash)
    {
        smashes.Add(smash);
    }

    public void UnregisterSmash(Smash smash)
    {
        smashes.Remove(smash);
    }

}