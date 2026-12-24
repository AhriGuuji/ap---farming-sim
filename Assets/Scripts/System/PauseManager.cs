using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Linq;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance { get; private set; }

    private readonly HashSet<IPausable> _pausables = new HashSet<IPausable>();
    private readonly HashSet<IMenu> _otherMenus = new HashSet<IMenu>();
    public bool IsPaused { get; private set; }
    public bool ExistOpenMenu => _otherMenus.Any(m => m.IsOpen());

    [SerializeField] private string pauseActionName = "Pause";
    [SerializeField] private GameObject pauseMenu;
    private InputAction _pauseInput;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        // Singleton setup
        if (Instance != null && Instance != this) 
        {
            Destroy(this);
            return;
        }
        Instance = this;
        Debug.Log(name + ": Hi I started!!");

        _pauseInput = InputSystem.actions?.FindAction(pauseActionName);
    }

    private void Start()
    {
        if (DayManager.Instance != null)
            DayManager.Instance.OnDayEnd += ForceToCloseAllMenus;
    }

    private void OnEnable() 
    {
        if (_pauseInput != null) _pauseInput.performed += OnPauseInput;
    }
    private void OnDisable()
    {
        if (_pauseInput != null) _pauseInput.performed -= OnPauseInput;
    }

    private void OnDestroy()
    {
        if (DayManager.Instance != null)
            DayManager.Instance.OnDayEnd -= ForceToCloseAllMenus;
        if (Instance == this) Instance = null;
    }

    private void OnPauseInput(InputAction.CallbackContext context)
    {
        TogglePause();
    }

    public void TogglePause()
    {
        if (ExistOpenMenu) return;
        SetPaused(!IsPaused);
    }

    public void MenuTogglePause()
    {
        if (ExistOpenMenu) SetPaused(true);
        else if (!pauseMenu.activeSelf) SetPaused(false);
    }

    private void SetPaused(bool paused)
    {
        if (IsPaused == paused) return;
        IsPaused = paused;
        foreach (IPausable p in _pausables.ToArray())
        {
            if (paused) p.Pause(); else p.Resume();
        }
        if (!ExistOpenMenu) pauseMenu.SetActive(paused);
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
        if (_otherMenus.Add(menu))
            menu.OnMenuChange += MenuTogglePause;
    }

    public void UnregisterMenu(IMenu menu)
    {
        if (menu == null) return;
        menu.OnMenuChange -= MenuTogglePause;
        _otherMenus.Remove(menu);
    }

    private void ForceToCloseAllMenus()
    {
        foreach (IMenu menu in _otherMenus.ToArray())
        {
            menu.CloseMenu();
        }
        if (IsPaused) SetPaused(false);
    }
}