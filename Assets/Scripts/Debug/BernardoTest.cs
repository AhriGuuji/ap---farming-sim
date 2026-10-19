using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    private Vector2 velocity = new Vector2(5f, 5f);

    [SerializeField]
    private string horizontalAxisName = "Horizontal";

    [SerializeField]
    private string verticalAxisName = "Vertical";

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private Quaternion initialRotation;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        initialRotation = transform.rotation;
    }

    void Update()
    {
        float moveDirX = Input.GetAxisRaw(horizontalAxisName);
        float moveDirY = Input.GetAxisRaw(verticalAxisName);

        // Flip the character when moving left or right
        if (moveDirX < 0)
        {
            transform.rotation = initialRotation *
                Quaternion.Euler(0f, 180f, 0f);
        }
        else if (moveDirX > 0)
        {
            transform.rotation = initialRotation;
        }

        // Prevent faster diagonal movement
        Vector2 movement = new Vector2(moveDirX, moveDirY).normalized;

        // Move horizontally and vertically
        rb.linearVelocity = new Vector2(
            movement.x * velocity.x,
            movement.y * velocity.y
        );
    }
}