using UnityEngine;
using UnityEngine.InputSystem;

public class SpriteRotator : MonoBehaviour
{
    [SerializeField] private float rotationDuration = 1f;  // how long the rotation lasts, in seconds
    private bool _isRotating = false;  // to prevent overlapping rotations

    void Update()
    {
        if (Keyboard.current.rightArrowKey.wasPressedThisFrame && !_isRotating)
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
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame && !_isRotating)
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
        _isRotating = false;  // reset the flag when rotation is complete
    }
}