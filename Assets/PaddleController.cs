using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PaddleController : MonoBehaviour
{
    public float speed = 12f;

    private Rigidbody2D rb;
    private float screenHalfWidthInWorldUnits;
    private float targetX; // PC + Mobile input uchun umumiy target pozitsiya

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        float halfWidth = transform.localScale.x / 2f;
        screenHalfWidthInWorldUnits = Camera.main.aspect * Camera.main.orthographicSize - halfWidth;

        targetX = rb.position.x; // Start pozitsiya
    }

    void Update()
    {
      
        HandleTouchInput();
    }

    void FixedUpdate()
    {
        // Yangi x pozitsiya
        float clampedX = Mathf.Clamp(targetX, -screenHalfWidthInWorldUnits, screenHalfWidthInWorldUnits);

        // Smooth harakat
        Vector2 newPos = new Vector2(clampedX, rb.position.y);
        rb.MovePosition(Vector2.Lerp(rb.position, newPos, speed * Time.fixedDeltaTime));
    }

    // --- PC keyboard input ---


    // --- MOBILE TOUCH input ---
    void HandleTouchInput()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(touch.position);
            targetX = worldPos.x;
        }
    }
}
