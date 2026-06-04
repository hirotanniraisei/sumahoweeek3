using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifeTime = 3f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Enemy ‚É“–‚½‚Á‚½‚çÁ‚·
        if (collision.CompareTag("Enemy"))
        {
            Destroy(collision.gameObject); // “G‚ğÁ‚·
            Destroy(gameObject);           // ’e‚àÁ‚·
        }


    }
}