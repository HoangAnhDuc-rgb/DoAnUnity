
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private float distance = 5f;

    [SerializeField] private GameObject coinPrefab;

    private Vector3 startPos;
    private bool movingRight = true;
    private bool isDead = false;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (isDead) return;

        float leftBound = startPos.x - distance;
        float rightBound = startPos.x + distance;

        if (movingRight)
        {
            transform.Translate(Vector2.right * speed * Time.deltaTime);

            if (transform.position.x >= rightBound)
            {
                movingRight = false;
                Flip();
            }
        }
        else
        {
            transform.Translate(Vector2.left * speed * Time.deltaTime);

            if (transform.position.x <= leftBound)
            {
                movingRight = true;
                Flip();
            }
        }
    }

    void Flip()
    {
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }

    public void Die()
    {
        if (isDead) return;

        isDead = true;

        if (coinPrefab != null)
        {
            for (int i = 0; i < 3; i++)
            {
                Vector3 spawnPos = transform.position +
                    new Vector3((i - 1) * 0.5f, 0.5f, 0);

                Instantiate(coinPrefab, spawnPos, Quaternion.identity);
            }
        }

        Destroy(gameObject);
    }
}
