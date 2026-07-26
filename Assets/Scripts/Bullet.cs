using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Suara")]
    public AudioClip enemyHitSound; // Suara saat musuh hancur

    void Start()
    {
        Destroy(gameObject, 2f);
    }

    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        if (hitInfo.CompareTag("Player"))
        {
            return;
        }

        if (hitInfo.CompareTag("Enemy"))
        {
            // Mainkan suara musuh hancur di lokasi tabrakan
            if (enemyHitSound != null)
            {
                AudioSource.PlayClipAtPoint(enemyHitSound, Camera.main.transform.position);
            }

            Destroy(hitInfo.gameObject);
        }

        Destroy(gameObject);
    }
}