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
    [SerializeField] private GameObject interactor;

    [Header("Animation Settings")]
    [SerializeField] private Animator animator;
    [SerializeField] private string walkXAnim = "Walk";
    [SerializeField] private string walkYAnim = "Climb";
    [SerializeField] private string isWalkingAnim = "isWalking";
    private InputAction _input;
    private bool _doingTask;

    private void Start()
    {
        _input = InputSystem.actions.FindAction(inputName);
        _doingTask = false;
    }

    private void FixedUpdate()
    {
        Vector2 direction = _input.ReadValue<Vector2>();

        if (_doingTask) 
            direction = Vector2.zero;

        Move(direction);
        Rotation(direction);
    }

    private void Move(Vector2 direction)
    {
        Vector2 targetVelocity = direction * moveSpeed;

        if (direction != Vector2.zero)
        {
            animator.SetBool(isWalkingAnim, true);

            animator.SetFloat(walkXAnim, direction.x);
            animator.SetFloat(walkYAnim, direction.y);
        }
        else
        {
            animator.SetBool(isWalkingAnim, false);
        }

        rb.linearVelocity = targetVelocity;
    }

    private void Rotation(Vector2 direction)
    {
        if (direction == Vector2.zero)
            return;

        float angle = Vector2.SignedAngle(-transform.up, direction);
        interactor.transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    public void StartTask()
    {
        _doingTask = true;
    }

    public void QuitTask()
    {
        _doingTask = false;
    }
}
