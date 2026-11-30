using UnityEngine;

public class enemybullet : MonoBehaviour
{
    public int damage;
    public float speed = 5;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        rb.linearVelocity = transform.right * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player") {
            collision.GetComponent<PlayerHealth>().PlayerDamange(damage);
        }

        Destroy(gameObject);
    }
}
