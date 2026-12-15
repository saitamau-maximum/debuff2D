using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("スポーン設定")]
    [InspectorName("敵プレハブ")]
    [SerializeField] private GameObject enemyPrefab;

    [InspectorName("出現位置")]
    [Tooltip("未設定の場合はスポナー自身の位置に出現します")]
    [SerializeField] private Transform spawnPoint;

    [Header("出現後の硬直設定")]
    [InspectorName("出現後の停止時間（秒）")]
    [Tooltip("敵が出現してから動き出すまでの待機時間")]
    [Min(0f)]
    [SerializeField] private float spawnFreezeDuration = 1.0f;

    [InspectorName("停止中に半透明で点滅させる")]
    [SerializeField] private bool blinkWhileFrozen = true;

    [Header("検知・出現条件")]
    [InspectorName("プレイヤー検知距離")]
    [Min(0.5f)]
    [SerializeField] private float detectionRange = 8f;

    [InspectorName("出現禁止距離（重なり防止）")]
    [Tooltip("出現位置とプレイヤーの距離がこの値未満のときはスポーンを待機します")]
    [Min(0f)]
    [SerializeField] private float minSpawnDistance = 2.0f;

    [InspectorName("1回のみスポーン")]
    [Tooltip("チェックを入れると、一度敵を出した後は再スポーンしません")]
    [SerializeField] private bool spawnOnce = false;

    [InspectorName("スポーン間隔（秒）")]
    [Min(0.1f)]
    [SerializeField] private float spawnInterval = 3f;

    [InspectorName("同時出現の上限数")]
    [Min(1)]
    [SerializeField] private int maxAliveCount = 3;

    private Transform playerTransform;
    private readonly List<GameObject> spawnedEnemies = new List<GameObject>();
    private float spawnTimer;
    private bool hasSpawnedOnce;

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }

        spawnTimer = spawnInterval;
    }

    private void Update()
    {
        if (enemyPrefab == null || playerTransform == null)
        {
            return;
        }

        if (spawnOnce && hasSpawnedOnce)
        {
            return;
        }

        // 1. スポナー本体とプレイヤーの距離をチェック
        float detectorDistance = Vector2.Distance(transform.position, playerTransform.position);
        if (detectorDistance > detectionRange)
        {
            return;
        }

        // 2. 出現位置とプレイヤーが近すぎる場合は重なり防止のため待機
        Vector3 targetSpawnPos = spawnPoint != null ? spawnPoint.position : transform.position;
        float spawnPosDistance = Vector2.Distance(targetSpawnPos, playerTransform.position);
        if (spawnPosDistance < minSpawnDistance)
        {
            return;
        }

        spawnedEnemies.RemoveAll(enemy => enemy == null);

        if (spawnedEnemies.Count >= maxAliveCount)
        {
            return;
        }

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            SpawnEnemy(targetSpawnPos);
            spawnTimer = 0f;
            hasSpawnedOnce = true;
        }
    }

    private void SpawnEnemy(Vector3 position)
    {
        GameObject enemy = Instantiate(enemyPrefab, position, Quaternion.identity);
        spawnedEnemies.Add(enemy);

        if (spawnFreezeDuration > 0f)
        {
            StartCoroutine(FreezeEnemyRoutine(enemy, spawnFreezeDuration));
        }
    }

    private IEnumerator FreezeEnemyRoutine(GameObject enemy, float duration)
    {
        // 敵に付いているAI・攻撃スクリプトを取得（HealthとUnity標準コンポーネントは除外）
        List<MonoBehaviour> aiScripts = new List<MonoBehaviour>();
        foreach (MonoBehaviour script in enemy.GetComponentsInChildren<MonoBehaviour>())
        {
            if (script == null) continue;

            string ns = script.GetType().Namespace;
            if (!string.IsNullOrEmpty(ns) && (ns.StartsWith("UnityEngine") || ns.StartsWith("TMPro")))
            {
                continue;
            }

            if (script.GetType().Name == "Health")
            {
                continue;
            }

            if (script.enabled)
            {
                script.enabled = false;
                aiScripts.Add(script);
            }
        }

        // 横方向の初速があれば止めておく（重力での着地は維持）
        Rigidbody2D rb = enemy.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }

        // 元のスプライト色を保存
        SpriteRenderer[] renderers = enemy.GetComponentsInChildren<SpriteRenderer>();
        Color[] originalColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
        {
            originalColors[i] = renderers[i].color;
        }

        // 指定時間だけ停止＆点滅演出
        float elapsed = 0f;
        float blinkInterval = 0.12f;
        bool isFaded = false;

        while (elapsed < duration)
        {
            // 停止中にプレイヤーの攻撃で倒された場合は安全に終了
            if (enemy == null)
            {
                yield break;
            }

            if (blinkWhileFrozen)
            {
                isFaded = !isFaded;
                float alphaMultiplier = isFaded ? 0.35f : 0.85f;
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] != null)
                    {
                        Color c = originalColors[i];
                        c.a *= alphaMultiplier;
                        renderers[i].color = c;
                    }
                }
            }

            float wait = Mathf.Min(blinkInterval, duration - elapsed);
            yield return new WaitForSeconds(wait);
            elapsed += wait;
        }

        if (enemy == null)
        {
            yield break;
        }

        // スプライトの色を元に戻す
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
            {
                renderers[i].color = originalColors[i];
            }
        }

        // AI・攻撃スクリプトを再開
        foreach (MonoBehaviour script in aiScripts)
        {
            if (script != null)
            {
                script.enabled = true;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        // 検知範囲（黄色）
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        // 出現位置と出現禁止範囲（赤色）
        Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(pos, minSpawnDistance);
    }
}