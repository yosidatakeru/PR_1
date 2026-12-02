using UnityEngine;

// Rigidbodyコンポーネントを必須とし、未追加の場合は自動付与する
[RequireComponent(typeof(Rigidbody))]
public class BulletShootScript : MonoBehaviour
{
    // 弾の基本移動速度、生存時間、誘導の強さ、索敵・急旋回判定の半径
    private float speed = 170f;
    private float lifetime = 5f;
    private float homingStrength = 10f;
    private float detectionRadius = 7.5f;

    // キャッシュするコンポーネントと参照オブジェクト
    private Rigidbody rb;
    private SphereCollider sphereCollider;
    private GameObject target;
    private PlayerController playerController;

    // 現在の進行方向（単位ベクトル）
    private Vector3 moveDirection;

    // 平方根計算を省いて距離比較を高速化するため、検出半径の2乗を保持
    private float detectionRadiusSqr;

    private void Start()
    {
        // 必要なコンポーネントを取得
        rb = GetComponent<Rigidbody>();
        sphereCollider = GetComponent<SphereCollider>();

        // 距離判定用に検出半径の2乗を事前計算
        detectionRadiusSqr = detectionRadius * detectionRadius;

        // 元の発射方向を維持（"Frame"タグのオブジェクトへ向かう方向を初期進行方向とする）
        GameObject player = GameObject.FindGameObjectWithTag("Frame");

        if (player != null)
        {
            moveDirection =
                (player.transform.position - transform.position).normalized;
        }
        else
        {
            moveDirection = transform.forward;
        }

        // 元と同じタイミングで敵を検索
        target = FindClosestEnemy();

        // 一定時間後に削除（メモリリークや弾の残存を防ぐ）
        Destroy(gameObject, lifetime);

        // PlayerControllerを取得して自機の前進速度を参照できるようにする
        GameObject playerObject = GameObject.Find("Player");

        if (playerObject != null)
        {
            playerController = playerObject.GetComponent<PlayerController>();
        }
    }

    private void Update()
    {
        // 元の加速処理を維持（毎フレーム自機の前進速度を加算）
        if (playerController != null)
        {
            speed += playerController.forwardSpeed;
        }

        // 元の移動処理を維持（フレーム時間に比例して座標を直接更新）
        transform.position += moveDirection * speed * Time.deltaTime;

        // ターゲットがいない場合だけ再検索
        if (target == null)
        {
            target = FindClosestEnemy();
        }

        // ターゲットが存在する場合は進行方向を誘導・更新
        if (target != null)
        {
            Vector3 offset = target.transform.position - transform.position;
            float distanceSqr = offset.sqrMagnitude;

            // ゼロ除算（0ベクトル正規化）を防ぐため、一定以上の距離がある場合のみ処理
            if (distanceSqr > 0.000001f)
            {
                Vector3 directionToTarget = offset.normalized;

                // 検出範囲内なら即座に方向転換
                if (distanceSqr < detectionRadiusSqr)
                {
                    moveDirection = directionToTarget;
                }
                else
                {
                    // 検出範囲外では球面線形補間（Slerp）で滑らかに誘導
                    // ※Update内でTime.fixedDeltaTimeを使用しているため、物理更新周期に依存する点に注意
                    moveDirection = Vector3.Slerp(
                        moveDirection,
                        directionToTarget,
                        homingStrength * 2f * Time.fixedDeltaTime
                    ).normalized;
                }
            }
        }

        // 元のRigidbody速度更新を維持（物理挙動や衝突判定の速度情報と同期）
        rb.velocity = moveDirection * speed;

        // Sceneビュー上で現在の進行方向を青い線で可視化（デバッグ用）
        Debug.DrawLine(
            transform.position,
            transform.position + moveDirection * 3f,
            Color.blue
        );
    }

    // 検出範囲内で最も近い敵を検索
    private GameObject FindClosestEnemy()
    {
        // "Enemy"タグを持つ全オブジェクトを取得
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        GameObject closestEnemy = null;
        float closestDistanceSqr = detectionRadiusSqr;

        Vector3 position = transform.position;

        foreach (GameObject enemy in enemies)
        {
            // 念のため破棄済み・非アクティブ等の参照チェックを挟む場合はここで対応
            Vector3 offset = enemy.transform.position - position;
            float distanceSqr = offset.sqrMagnitude;

            // これまでの最短距離より近ければ更新
            if (distanceSqr < closestDistanceSqr)
            {
                closestEnemy = enemy;
                closestDistanceSqr = distanceSqr;
            }
        }

        return closestEnemy;
    }

    // 他のコライダーと衝突した際の処理
    private void OnCollisionEnter(Collision collision)
    {
        // 敵側の壁（"EnemyWoll"タグ）に当たったら多重ヒット防止のためコライダーを無効化して破棄
        if (collision.gameObject.CompareTag("EnemyWoll"))
        {
            if (sphereCollider != null)
            {
                sphereCollider.enabled = false;
            }

            Destroy(gameObject);
        }

        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (sphereCollider != null)
            {
                sphereCollider.enabled = false;
            }

            Destroy(gameObject);
        }
    }
    // Unityエディタ上でオブジェクト選択時のみ検出範囲を赤いワイヤー球で表示
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}