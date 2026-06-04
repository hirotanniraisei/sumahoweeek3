
using UnityEngine;

public class shot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float bulletSpeed = 10f;
    public Transform muzzle;

    private Vector2 startPos;
    private bool isSwiping = false;

    void Update()
    {
        // --- スマホ ---
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                startPos = touch.position;
                isSwiping = true;
            }
            else if (touch.phase == TouchPhase.Ended && isSwiping)
            {
                Vector2 endPos = touch.position;
                Shoot(startPos, endPos);
                isSwiping = false;
            }
        }

        // --- PC（ドラッグ） ---
        if (Input.GetMouseButtonDown(0))
        {
            startPos = Input.mousePosition;
            isSwiping = true;
        }
        else if (Input.GetMouseButtonUp(0) && isSwiping)
        {
            Vector2 endPos = Input.mousePosition;
            Shoot(startPos, endPos);
            isSwiping = false;
        }
    }

    void Shoot(Vector2 start, Vector2 end)
    {
        // 開始 → 終了 で方向を作る
        Vector3 startWorld = Camera.main.ScreenToWorldPoint(start);
        Vector3 endWorld = Camera.main.ScreenToWorldPoint(end);

        startWorld.z = 0f;
        endWorld.z = 0f;

        Vector2 direction = (endWorld - startWorld).normalized;

        // 弾生成
        GameObject bullet = Instantiate(bulletPrefab, muzzle.position, Quaternion.identity);

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        rb.linearVelocity = direction * bulletSpeed;

        // 向き調整（任意）
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        bullet.transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}
