using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class QuickMovement : MonoBehaviour
{
    [Header("Input System")]
    [SerializeField] private string inputName;
    [Header("Move Settings")]
    [SerializeField] private Vector2 moveSpeed;
    [SerializeField] private Rigidbody2D rigidBody;
    private InputAction _input;
    private Vector2 _direction;

    private void Start()
    {
        _input = InputSystem.actions.FindAction(inputName);
    }

    private void FixedUpdate()
    {
        _direction = _input.ReadValue<Vector2>();

        HandleMovement();
    }

    private void HandleMovement()
    {
        Vector2 targetVelocity = _direction * moveSpeed;
        rigidBody.linearVelocity = targetVelocity;
    }
}