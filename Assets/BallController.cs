using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
public class BallController : MonoBehaviour
{
    [Header("Sozlamalar")]
    public float speed = 8f;             // To‘p tezligi
    public float minVerticalSpeed = 2f;  // Minimal y tezligi
    public float minHorizontalSpeed = 1f; // Minimal x tezligi

    private Rigidbody2D rb;
    private bool isGameOver = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        rb.gravityScale = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        // Boshlang‘ich yo‘nalish: yuqoriga va ozgina random x
        Vector2 dir = new Vector2(Random.Range(-0.7f, 0.7f), 1f).normalized;
        rb.linearVelocity = dir * speed;
    }

    void FixedUpdate()
    {
        // Har doim tezlikni barqaror saqlaymiz
        NormalizeVelocity();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Vector2 currentVel = rb.linearVelocity;

        
         if (collision.gameObject.CompareTag("Paddle"))
        {
            // Paddle markazidan masofaga qarab burchakni aniqlaymiz
            float paddleWidth = collision.collider.bounds.size.x;
            float offsetX = (transform.position.x - collision.transform.position.x) / (paddleWidth / 2f);
            offsetX = Mathf.Clamp(offsetX, -1f, 1f);

            Vector2 dir = new Vector2(offsetX * 1.5f, 1f).normalized;
            rb.linearVelocity = dir * speed;
        }
        else if (collision.gameObject.CompareTag("Block"))
        {
            // Destroy(collision.gameObject);

            // if (collision.contacts.Length > 0)
            // {
            //     Vector2 normal = collision.contacts[0].normal;
            //     rb.linearVelocity = Vector2.Reflect(currentVel, normal).normalized * speed;
            // }
        }

        // Velocity har doim normallashtiriladi
        NormalizeVelocity();
    }

    private void NormalizeVelocity()
    {
        Vector2 v = rb.linearVelocity;

        // Minimal vertikal tezlikni saqlaymiz
        if (Mathf.Abs(v.y) < minVerticalSpeed)
            v.y = Mathf.Sign(v.y) * minVerticalSpeed;

        // Minimal gorizontal tezlikni saqlaymiz
        if (Mathf.Abs(v.x) < minHorizontalSpeed)
            v.x = Mathf.Sign(v.x) * minHorizontalSpeed;

        rb.linearVelocity = v.normalized * speed;
    }

    void Update()
    {

        // Pastga tushib ketdi → Game Over
        if (transform.position.y < -6f && !isGameOver)
        {
            isGameOver = true;
            Debug.Log("GAME OVER!");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        // Agar barcha bloklar yo‘q bo‘lsa → Win
        if (GameObject.FindGameObjectsWithTag("Block").Length == 0 && !isGameOver)
        {
            isGameOver = true;
            Debug.Log("WINNER!!! 🎉🎉");
        }
    }
}
