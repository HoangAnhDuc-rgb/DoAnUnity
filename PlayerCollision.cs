using UnityEngine;
using System.Collections;

public class PlayerCollision : MonoBehaviour
{
    private GameManager gameManager;
    private AudioManager audioManager;

    private Rigidbody2D rb;
    private Collider2D playerCollider;

    [SerializeField] private float bounceForce = 10f;
    [SerializeField] private int blinkCount = 3;           
    [SerializeField] private float blinkInterval = 0.05f;  
    private SpriteRenderer spriteRenderer;
    private float invincibleUntil;
    private Vector3 spawnPoint;
    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>(); 
        audioManager = FindAnyObjectByType<AudioManager>();

        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        spawnPoint = transform.position;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (gameManager.IsGameOver() || gameManager.IsGameWin()) //2.3
            return;

        if (collision.CompareTag("Coin"))
        {
            Destroy(collision.gameObject);

            audioManager.PlayCoinSound();
            gameManager.AddScore(1);
        }
        else if (collision.CompareTag("Trap"))
        {
            TakeHit();
        }
        else if (collision.CompareTag("Enemy"))
        {
            bool isStomping =                        //2.4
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
                TakeHit();
            }
        }
        else if (collision.CompareTag("Key"))
        {
            Destroy(collision.gameObject);
            gameManager.GameWin();
        }
    }
    private void TakeHit()
    {
        if (Time.time < invincibleUntil) return; 

        bool stillAlive = gameManager.LoseLife();

        if (stillAlive)
        {
            invincibleUntil = Time.time + blinkCount * blinkInterval * 2f;
            StartCoroutine(Blink());
        }
    }
    private IEnumerator Blink()
    {
        for (int i = 0; i < blinkCount; i++)
        {
            spriteRenderer.enabled = false;
            yield return new WaitForSecondsRealtime(blinkInterval);
            spriteRenderer.enabled = true;
            yield return new WaitForSecondsRealtime(blinkInterval);
        }
    }
}
