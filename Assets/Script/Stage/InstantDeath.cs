
using System.Collections;
using UnityEngine;

public class InstantDeath : MonoBehaviour
{
    [Header("即死判定")]
    [SerializeField] private Vector2 boxSize = new Vector2(3f, 1f);
    [SerializeField] private float checkInterval = 1f;
    [SerializeField] private LayerMask playerLayer;

    [Header("色の設定")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color dangerColor = Color.red;

[SerializeField] private float dangerDuration = 0.2f;

    private void Start()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        StartCoroutine(CheckPlayerRoutine());
    }

    

    private IEnumerator CheckPlayerRoutine()
    {
        while (true)
        {
            // 赤色にする
            if (spriteRenderer != null)
            {
                spriteRenderer.color = dangerColor;
            }

            // 赤色の間もPlayerを判定する
            Collider2D hit = Physics2D.OverlapBox(
                transform.position,
                boxSize,
                0f,
                playerLayer
            );

            if (hit != null)
            {
                Health health = hit.GetComponent<Health>();

                if (health != null && !health.IsDead)
                {
                    health.Kill();
                }
            }

            // 赤色を維持する時間
            yield return new WaitForSeconds(dangerDuration);

            // 通常色に戻す
            if (spriteRenderer != null)
            {
                spriteRenderer.color = normalColor;
            }

            // 次の判定まで待つ
            yield return new WaitForSeconds(
                checkInterval - dangerDuration
            );
        }
    }



    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, boxSize);
    }
}
