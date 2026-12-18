using UnityEngine;

public class EnemyDespawner : MonoBehaviour
{
    [Header("距離デスポーン設定")]
    [InspectorName("距離でデスポーンする")]
    [Tooltip("オンにすると、プレイヤーから一定距離離れたときに自動で消去します")]
    [SerializeField] private bool enableDistanceDespawn = true;

    [InspectorName("横方向（X軸）のみで距離判定")]
    [Tooltip("オンにすると、プレイヤーが穴に落ちたり高台に登ったりしても敵が消えなくなります")]
    [SerializeField] private bool horizontalOnly = true;

    [InspectorName("プレイヤー落下中はデスポーンしない")]
    [Tooltip("プレイヤーが下限Y座標より下にいる間は距離デスポーンを一時停止します")]
    [SerializeField] private bool ignoreWhilePlayerFalling = true;

    [InspectorName("デスポーン距離")]
    [Tooltip("プレイヤーからこの距離以上離れたら消去します（スポナーの検知距離より大きく設定）")]
    [Min(1f)]
    [SerializeField] private float despawnDistance = 15f;

    [Header("落下・寿命デスポーン設定")]
    [InspectorName("落下でデスポーンする")]
    [Tooltip("敵自身が足場から落ちてステージ下限を超えたときに消去します")]
    [SerializeField] private bool enableFallDespawn = true;

    [InspectorName("デスポーンするY座標（下限）")]
    [SerializeField] private float despawnMinY = -20f;

    [InspectorName("生存時間（秒・0で無制限）")]
    [Tooltip("0より大きい値を設定すると、出現から指定秒数後に自動で消去します")]
    [Min(0f)]
    [SerializeField] private float lifetime = 0f;

    private Transform playerTransform;
    private float aliveTimer;

    private void Start()
    {
        FindPlayer();
    }

    private void Update()
    {
        // 1. 敵自身の落下判定（敵が穴に落ちたときはプレイヤー位置に関係なく消す）
        if (enableFallDespawn && transform.position.y <= despawnMinY)
        {
            Destroy(gameObject);
            return;
        }

        // 2. 生存時間（寿命）判定
        if (lifetime > 0f)
        {
            aliveTimer += Time.deltaTime;
            if (aliveTimer >= lifetime)
            {
                Destroy(gameObject);
                return;
            }
        }

        // 3. プレイヤーとの距離判定
        if (enableDistanceDespawn)
        {
            if (playerTransform == null)
            {
                FindPlayer();
                if (playerTransform == null) return;
            }

            // プレイヤーが非アクティブ（死亡演出中など）のときは消さない
            if (!playerTransform.gameObject.activeInHierarchy)
            {
                return;
            }

            // プレイヤーが落下ライン以下にいる間は距離デスポーンをスキップ
            if (ignoreWhilePlayerFalling && playerTransform.position.y <= despawnMinY)
            {
                return;
            }

            float distance = horizontalOnly
                ? Mathf.Abs(transform.position.x - playerTransform.position.x)
                : Vector2.Distance(transform.position, playerTransform.position);

            if (distance >= despawnDistance)
            {
                Destroy(gameObject);
            }
        }
    }

    private void FindPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!enableDistanceDespawn) return;

        Gizmos.color = Color.cyan;
        if (horizontalOnly)
        {
            // 横軸判定の場合は左右の境界線を縦線で表示
            Vector3 left = transform.position + Vector3.left * despawnDistance;
            Vector3 right = transform.position + Vector3.right * despawnDistance;
            Gizmos.DrawLine(left + Vector3.up * 5f, left + Vector3.down * 5f);
            Gizmos.DrawLine(right + Vector3.up * 5f, right + Vector3.down * 5f);
        }
        else
        {
            Gizmos.DrawWireSphere(transform.position, despawnDistance);
        }
    }
}