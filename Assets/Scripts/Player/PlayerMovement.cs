using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour, IPausable
{
    [Header("Input System")]
    [SerializeField] private string inputName;
    
    [Header("Move Settings")]
    [SerializeField] private Vector2 moveSpeed;
    [SerializeField] private Rigidbody2D rigidBody;

    [Header("Animation Settings")]
    [SerializeField] private Animator animator;
    [SerializeField] private string walkXAnim = "Walk";
    [SerializeField] private string walkYAnim = "Climb";
    [SerializeField] private string isWalkingAnim = "isWalking";
    private InputAction _input;
    private bool _doingTask;
    private Vector2 _direction;

    private void Start()
    {
        if (PauseManager.Instance != null)
            PauseManager.Instance.Register(this);
        
        _input = InputSystem.actions.FindAction(inputName);
        _doingTask = false;
    }

    private void FixedUpdate()
    {
        _direction = _input.ReadValue<Vector2>();

        if (_doingTask) 
            _direction = Vector2.zero;

        HandleMovement();
    }

    private void HandleMovement()
    {
        Vector2 targetVelocity = _direction * moveSpeed;

        if (_direction != Vector2.zero)
        {
            if (animator != null)
            {
                animator.SetBool(isWalkingAnim, true);

                animator.SetFloat(walkXAnim, _direction.x);
                animator.SetFloat(walkYAnim, _direction.y);
            }
        }
        else
        {
            if (animator != null)
            {
                animator.SetBool(isWalkingAnim, false);
            }
        }

        rigidBody.linearVelocity = targetVelocity;
    }

    public float? FacingAngle()
    {
        if (_direction == Vector2.zero)
            return null;

        float angle = Vector2.SignedAngle(-transform.up, _direction);
        return angle;
    }

    public void StartTask()
    {
        _doingTask = true;
    }

    public void QuitTask()
    {
        _doingTask = false;
    }

    public void Pause()
    {
        enabled = false;
        rigidBody.linearVelocity = Vector2.zero;
        if (animator != null)
            animator.speed = 0;
    }

    public void Resume()
    {
        enabled = true;
        if (animator != null)
            animator.speed = 1;
    }

    private void OnDestroy()
    {
        PauseManager.Instance.Unregister(this);
    }
}
