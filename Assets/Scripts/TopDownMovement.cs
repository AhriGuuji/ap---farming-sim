using UnityEngine;
using UnityEngine.InputSystem;

public class TopDownMovement : MonoBehaviour
{
    [Header("Input System")]
    [SerializeField] private string move;
    [Header("Move Settings")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private Rigidbody2D rb;
    private InputAction input;

    private void Start()
    {
        input = InputSystem.actions.FindAction(move);
    }

    private void FixedUpdate()
    {
        Vector2 direction = input.ReadValue<Vector2>();
        
        rb.linearVelocity = moveSpeed * direction;
    }
}
