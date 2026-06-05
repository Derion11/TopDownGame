using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Pengaturan Musuh")]
    public float moveSpeed = 3f;

    // Untuk menyimpan referensi ke pemain agar bisa dikejar
    private Transform playerTransform;
    private Rigidbody2D rb;
    private Vector2 movement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Musuh mencari objek dengan tag "Player" secara otomatis saat baru muncul
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }

    void Update()
    {
        // Jika pemain masih ada (belum hancur/mati)
        if (playerTransform != null)
        {
            // Menghitung arah dari posisi musuh ke posisi pemain
            Vector3 direction = playerTransform.position - transform.position;

            // Menentukan arah rotasi (Musuh melihat ke arah pemain)
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            rb.rotation = angle;

            // Menyimpan arah gerakan (dinormalisasi agar kecepatannya konstan)
            direction.Normalize();
            movement = direction;
        }
        else
        {
            // Jika pemain sudah tidak ada (hancur), musuh berhenti bergerak
            movement = Vector2.zero;
        }
    }

    void FixedUpdate()
    {
        // Menggerakkan musuh berdasarkan arah yang sudah dihitung
        rb.MovePosition((Vector2)transform.position + (movement * moveSpeed * Time.fixedDeltaTime));
    }

    // Fungsi ini dipanggil ketika musuh bersentuhan dengan objek fisika lain
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Cek apakah yang ditabrak adalah pemain (One-Hit Kill)
        if (collision.gameObject.CompareTag("Player"))
        {
            // Hancurkan pemain
            Destroy(collision.gameObject);

            // Panggil fungsi Game Over di GameManager
            // Karena ini untuk anak-anak, kita gunakan cara paling sederhana untuk mencari GameManager
            FindObjectOfType<GameManager>().GameOver();
        }
    }
}