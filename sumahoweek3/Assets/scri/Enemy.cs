using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float fallSpeed = 3f;

    void Update()
    {
        // ‰º‚É—‚¿‚é
        transform.Translate(Vector2.down * fallSpeed * Time.deltaTime);

        // ‰æ–ÊŠO‚É—‚¿‚½‚çÁ‚·
        Vector3 bottom = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, -0.2f, 0));
        if (transform.position.y < bottom.y)
        {
            Destroy(gameObject);
        }
    }
}
