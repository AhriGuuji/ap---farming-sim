using UnityEngine;
using UnityEngine.InputSystem;

public class SpriteRotator : MonoBehaviour
{
    [SerializeField] private string inputName = "Move";
    [SerializeField] private float rotationDuration = 1f;
    private bool _isRotating = false;
    private InputAction _input;

    private void Start()
    {
        _input = InputSystem.actions.FindAction(inputName);
    }

    void Update()
    {
        Vector2 inputVector = _input.ReadValue<Vector2>();

        if (inputVector.x > 0 && !_isRotating)
        {
            _isRotating = true;
            iTween.RotateTo(gameObject, iTween.Hash(
                "rotation", transform.rotation.eulerAngles + new Vector3(0f, 0f, 45f),
                "time",     rotationDuration,
                "easetype", iTween.EaseType.easeInOutSine,
                "looptype", iTween.LoopType.none,
                "oncomplete", "ResetRotationFlag"
            ));
        }
        if (inputVector.x < 0 && !_isRotating)
        {
            _isRotating = true;
            iTween.RotateTo(gameObject, iTween.Hash(
                "rotation", transform.rotation.eulerAngles + new Vector3(0f, 0f, -45f),
                "time",     rotationDuration,
                "easetype", iTween.EaseType.easeInOutSine,
                "looptype", iTween.LoopType.none,
                "oncomplete", "ResetRotationFlag"
            )); 
        }
    }

    private void ResetRotationFlag()
    {
        _isRotating = false;
    }
}