using UnityEngine;
using UnityEngine.InputSystem;

public class TopDownMovement : MonoBehaviour
{
    [Header("Input System")]
    [SerializeField] private string inputName;
    [Header("Move Settings")]
    [SerializeField] private Vector2 moveSpeed;
    [SerializeField] private float acceleration;
    [SerializeField] private float deacceleration;
    [SerializeField] private Rigidbody2D rb;
    private InputAction _input;

    private void Start()
    {
        _input = InputSystem.actions.FindAction(inputName);
    }

    private void FixedUpdate()
    {
        Vector2 direction = _input.ReadValue<Vector2>();

        Vector2 targetVelocity = direction * moveSpeed;

        float speed = Vector2.Dot(direction, rb.linearVelocity) == 0 
            ? deacceleration 
            : acceleration;

        rb.linearVelocity = Vector2.MoveTowards(
            rb.linearVelocity,
            targetVelocity,
            speed * Time.fixedDeltaTime);
    }
}
