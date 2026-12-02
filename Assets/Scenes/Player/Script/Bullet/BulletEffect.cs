using UnityEngine;

public class BulletEffect : MonoBehaviour
{
    [SerializeField] private GameObject bulletEffect;
    [SerializeField] private Vector3 particlePosition = Vector3.zero;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("EnemyWoll"))
        {
            Instantiate(
                bulletEffect,
                new Vector3(
                    transform.position.x,
                    transform.position.y + particlePosition.y,
                    transform.position.z
                ),
                Quaternion.identity
            );
        }
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Instantiate(
                bulletEffect,
                new Vector3(
                    transform.position.x,
                    transform.position.y + particlePosition.y,
                    transform.position.z
                ),
                Quaternion.identity
            );
        }
    }
}