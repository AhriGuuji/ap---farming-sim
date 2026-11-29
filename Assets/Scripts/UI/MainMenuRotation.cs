using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MainMenuRotation : MonoBehaviour
{
    [SerializeField] private string inputName = "Move";
    [SerializeField] private float rotationDuration = 1f;
    [SerializeField] private Button[] buttons;
    private bool _isRotating = false;
    private InputAction _input;
    private int _index;

    private void Start()
    {
        _input = InputSystem.actions.FindAction(inputName);
        _index = 0;
    }

    void Update()
    {
        if (PauseManager.Instance.ExistOpenMenu)
            return;

        Vector2 inputVector = _input.ReadValue<Vector2>();

        if (inputVector.x > 0 && !_isRotating)
        {
            buttons[_index].interactable = false;
            _index++;
            if (_index >= buttons.Count())
                _index = 0;
            
            _isRotating = true;
            iTween.RotateTo(gameObject, iTween.Hash(
                "rotation", transform.rotation.eulerAngles + new Vector3(0f, 0f, 45f),
                "time",     rotationDuration,
                "easetype", iTween.EaseType.easeInOutSine,
                "looptype", iTween.LoopType.none,
                "oncomplete", "UpdateInteractable"
            ));
        }
        if (inputVector.x < 0 && !_isRotating)
        {
            buttons[_index].interactable = false;
            _index--;
            if (_index < 0)
                _index = buttons.Count()-1;

            _isRotating = true;
            iTween.RotateTo(gameObject, iTween.Hash(
                "rotation", transform.rotation.eulerAngles + new Vector3(0f, 0f, -45f),
                "time",     rotationDuration,
                "easetype", iTween.EaseType.easeInOutSine,
                "looptype", iTween.LoopType.none,
                "oncomplete", "UpdateInteractable"
            )); 
        }
    }

    private void UpdateInteractable()
    {
        _isRotating = false;
        buttons[_index].interactable = true;
    }
}