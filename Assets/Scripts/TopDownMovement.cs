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
    [SerializeField] private Animator _anim;
    [SerializeField] private string walkXAnim = "Walk";
    [SerializeField] private string walkYAnim = "Climb";
    [SerializeField] private string rotAnim = "Rotation";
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

        _anim.SetFloat(walkXAnim, targetVelocity.x);
        _anim.SetFloat(walkYAnim, targetVelocity.y);
        rb.linearVelocity = targetVelocity;
        /*
        float speed = Vector2.Dot(direction, rb.linearVelocity) == 0 
            ? deacceleration 
            : acceleration;

        rb.linearVelocity = Vector2.MoveTowards(
            rb.linearVelocity,
            targetVelocity,
            speed * Time.fixedDeltaTime);*/
    }

    private void Rotation(Vector2 direction)
    {
        if (direction == Vector2.zero)
            return;

        float angle = Vector2.SignedAngle(-transform.up, direction);
        _anim.SetFloat(rotAnim, angle);
        interactor.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        //rb.MoveRotation(rb.rotation + angle);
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
