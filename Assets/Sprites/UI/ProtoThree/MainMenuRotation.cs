using UnityEngine;

public class SpriteRotator : MonoBehaviour
{
    public float rotationSpeed = 180f;   // degrees per second
    public float rotationDuration = 1f;  // how long the rotation lasts, in seconds

    private float timer = 0f;            // time left to keep rotating
    private float direction = 0f;        // -1 = right (clockwise), 1 = left (counter-clockwise)

    void Update()
    {
        // Right arrow: start rotating clockwise
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            direction = -1f;
            timer = rotationDuration;
        }

        // Left arrow: start rotating counter-clockwise
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            direction = 1f;
            timer = rotationDuration;
        }

        // Rotate only while there is time left
        if (timer > 0f)
        {
            float step = Mathf.Min(Time.deltaTime, timer); // avoids overshooting on the last frame
            transform.Rotate(0f, 0f, direction * rotationSpeed * step);
            timer -= Time.deltaTime;
        }
    }
}