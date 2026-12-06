
using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private GameManager gameManager;
    private AudioManager audioManager;

    private Rigidbody2D rb;
    private Collider2D playerCollider;

    [SerializeField] private float bounceForce = 10f;

    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        audioManager = FindAnyObjectByType<AudioManager>();

        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (gameManager.IsGameOver() || gameManager.IsGameWin())
            return;

        if (collision.CompareTag("Coin"))
        {
            Destroy(collision.gameObject);

            audioManager.PlayCoinSound();
            gameManager.AddScore(1);
        }
        else if (collision.CompareTag("Trap"))
        {
            gameManager.GameOver();
        }
        else if (collision.CompareTag("Enemy"))
        {
            bool isStomping =
                rb.linearVelocity.y <= 0 &&
                playerCollider.bounds.min.y > collision.bounds.center.y;

            if (isStomping)
            {
                Enemy enemy = collision.GetComponent<Enemy>();

                if (enemy != null)
                {
                    enemy.Die();

                    rb.linearVelocity = new Vector2(
                        rb.linearVelocity.x,
                        bounceForce
                    );
                }
            }
            else
            {
                gameManager.GameOver();
            }
        }
        else if (collision.CompareTag("Key"))
        {
            Destroy(collision.gameObject);
            gameManager.GameWin();
        }
    }
}
