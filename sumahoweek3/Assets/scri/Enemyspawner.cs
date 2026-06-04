using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;  // 敵のプレハブ
    public float spawnInterval = 1.5f; // 出現間隔

    void Start()
    {
        InvokeRepeating("SpawnEnemy", 1f, spawnInterval);
    }

    void SpawnEnemy()
    {
        // カメラの上の位置
        Vector3 top = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 1.2f, 0));
        top.z = 0f;

        // 横位置をランダムに
        float randomX = Random.Range(-3f, 3f);

        Vector3 spawnPos = new Vector3(top.x + randomX, top.y, 0f);

        // 敵を生成
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}
