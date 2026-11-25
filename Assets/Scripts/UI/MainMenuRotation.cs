using UnityEngine;
using UnityEngine.InputSystem;

public class SpriteRotator : MonoBehaviour
{
    public float rotationDuration = 1f;  // how long the rotation lasts, in seconds

    void Update()
    {
        if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            iTween.RotateTo(gameObject, new Vector3(0f, 0f, 90f), rotationDuration);
        }
        if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            iTween.RotateTo(gameObject, new Vector3(0f, 0f, 90f), rotationDuration);
        }
    }
}