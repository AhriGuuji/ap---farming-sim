using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Linq;
using System;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance { get; private set; }

    private readonly HashSet<IPausable> _pausables = new HashSet<IPausable>();
    private readonly HashSet<IMenu> _otherMenus = new HashSet<IMenu>();
    public bool IsPaused { get; private set; }
    public bool ExistOpenMenu { get; private set; }

    [SerializeField] private string pauseActionName = "Pause";
    [SerializeField] private GameObject pauseMenu;
    private InputAction _pauseInput;

    private void Awake()
    {
        // Singleton setup
        if (Instance != null && Instance != this) 
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
        _pauseInput = InputSystem.actions.FindAction(pauseActionName);
        ExistOpenMenu = false;
    }

    private void Start()
    {
        if (DayManager.Instance != null)
            DayManager.Instance.OnDayEnd += ForceToCloseAllMenus;
    }

    private void OnEnable() => _pauseInput.performed += OnPauseInput;
    private void OnDisable() => _pauseInput.performed -= OnPauseInput;

    private void OnPauseInput(InputAction.CallbackContext context)
    {
        TogglePause();
    }

    public void TogglePause()
    {
        if (ExistOpenMenu) return;

        IsPaused = !IsPaused;

        foreach (IPausable pausable in _pausables)
        {
            if (IsPaused) pausable.Pause();
            else          pausable.Resume();
        }

        pauseMenu.SetActive(IsPaused);
    }

    public void MenuTogglePause()
    {
        ExistOpenMenu = _otherMenus.Any(menu => menu.IsOpen());

        if(!ExistOpenMenu && !pauseMenu.activeSelf)
            IsPaused = !IsPaused;
        else
            IsPaused = true;

        foreach (IPausable pausable in _pausables)
        {
            if (IsPaused) pausable.Pause();
            else          pausable.Resume();
        }
    }

    public void Register(IPausable pausable)
    {
        if (pausable == null) return;
        
        _pausables.Add(pausable);

        if (IsPaused) pausable.Pause();
    }

    public void Unregister(IPausable pausable)
    {
        if (pausable == null) return;
        _pausables.Remove(pausable);
    }

    public void RegisterMenu(IMenu menu)
    {
        if (menu == null) return;

        menu.OnMenuChange += MenuTogglePause;
        
        _otherMenus.Add(menu);
    }

    public void UnregisterMenu(IMenu menu)
    {
        if (menu == null) return;
        _otherMenus.Remove(menu);
    }

    private void ForceToCloseAllMenus()
    {
        foreach (IMenu menu in _otherMenus)
        {
            menu.CloseMenu();
        }
        IsPaused = false;
    }
}