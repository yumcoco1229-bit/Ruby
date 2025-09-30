using UnityEngine;

public class CogBulletController : MonoBehaviour
{
    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    public void Launch(Vector2 direction, float force)
    {
        rb.AddForce(direction * force, ForceMode2D.Impulse);
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        EnemyController enemyCon = other.collider.GetComponent<EnemyController>();
        if (enemyCon != null)
        {
            enemyCon.Fix();
        }
        //Debug.Log("CogBullet Collision with" + other.gameObject);
            Destroy(gameObject);
    }
    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
