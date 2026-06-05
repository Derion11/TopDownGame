using System.Collections;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    void Start()
    {
        // Menghancurkan peluru otomatis setelah 2 detik
        // Ini penting agar peluru yang meleset tidak terbang selamanya dan membebani memori komputer
        Destroy(gameObject, 2f);
    }

    // Fungsi ini dipanggil ketika peluru menyentuh objek lain yang memiliki sistem Fisika (Collider)
    void OnTriggerEnter2D(Collider2D hitInfo)
    {
        // TODO: Nanti di Tahap 3, kita akan tambahkan logika untuk mengecek apakah yang ditabrak adalah "Musuh"
        // Cek jika peluru mengenai objek ber - tag "Enemy"
        if (hitInfo.CompareTag("Enemy"))
        {
            // Hancurkan musuh
            Destroy(hitInfo.gameObject);
        }

        // Untuk sekarang, hancurkan peluru jika menabrak apapun (dinding/musuh)
        Destroy(gameObject);
    }
}