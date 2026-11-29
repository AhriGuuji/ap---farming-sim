using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Linq;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance { get; private set; }

    private readonly HashSet<IPausable> _pausables = new HashSet<IPausable>();
    private readonly HashSet<GameObject> _otherMenus = new HashSet<GameObject>();
    public bool IsPaused { get; private set; }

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
    }

    private void OnEnable() => _pauseInput.performed += OnPauseInput;
    private void OnDisable() => _pauseInput.performed -= OnPauseInput;

    private void OnPauseInput(InputAction.CallbackContext context)
    {
        TogglePause();
    }

    public void TogglePause()
    {
        if (_otherMenus.Any(menu => menu.activeSelf)) return;

        IsPaused = !IsPaused;

        foreach (IPausable pausable in _pausables)
        {
            if (IsPaused) pausable.Pause();
            else          pausable.Resume();
        }

        pauseMenu.SetActive(IsPaused);
    }

    public void FreezeGame()
    {
        IsPaused = !IsPaused;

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

    public void RegisterMenu(GameObject menu)
    {
        if (menu == null) return;
        
        _otherMenus.Add(menu);

        if (IsPaused) menu.SetActive(false);
    }

    public void UnregisterMenu(GameObject menu)
    {
        if (menu == null) return;
        _otherMenus.Remove(menu);
    }
}