using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [Header("Pengaturan Menembak")]
    // Titik awal peluru keluar (biasanya diletakkan di ujung senjata)
    public Transform firePoint;
    // Menyimpan Prefab peluru yang akan ditembakkan
    public GameObject bulletPrefab;
    // Kekuatan dorongan peluru
    public float bulletForce = 20f;

    void Update()
    {
        // "Fire1" secara otomatis membaca klik kiri pada Mouse
        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        // 1. Mencetak/memunculkan peluru baru di posisi dan rotasi yang sama dengan FirePoint
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // 2. Mengambil komponen fisika dari peluru yang baru saja dicetak
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        // 3. Mendorong peluru lurus ke depan (sumbu Y lokal dari FirePoint) dengan kekuatan penuh seketika (Impulse)
        rb.AddForce(firePoint.up * bulletForce, ForceMode2D.Impulse);
    }
}