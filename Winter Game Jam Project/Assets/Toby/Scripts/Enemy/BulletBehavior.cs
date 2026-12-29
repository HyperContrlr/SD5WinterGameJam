using UnityEngine;

public class BulletBehavior : MonoBehaviour
{
    [SerializeField] public Bullet bulletType;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, bulletType.lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = transform.up * bulletType.bulletSpeed;
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject);
    }
}
