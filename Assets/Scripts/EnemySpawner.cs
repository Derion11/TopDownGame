using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Pengaturan Spawner")]
    // Cetakan musuh yang akan dimunculkan
    public GameObject enemyPrefab;

    // Titik-titik lokasi musuh akan muncul (bisa lebih dari satu)
    public Transform[] spawnPoints;

    // Waktu jeda antar kemunculan musuh (dalam detik)
    public float spawnRate = 2f;

    private float nextSpawnTime;

    void Update()
    {
        // Jika waktu saat ini sudah melewati batas waktu kemunculan berikutnya
        if (Time.time >= nextSpawnTime)
        {
            SpawnEnemy();

            // Menentukan waktu kemunculan musuh selanjutnya
            nextSpawnTime = Time.time + spawnRate;
        }
    }

    void SpawnEnemy()
    {
        // Cegah error jika belum ada titik kemunculan yang dimasukkan
        if (spawnPoints.Length == 0) return;

        // Memilih satu titik kemunculan secara acak dari daftar spawnPoints
        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform randomPoint = spawnPoints[randomIndex];

        // Mencetak musuh di titik acak yang terpilih
        Instantiate(enemyPrefab, randomPoint.position, randomPoint.rotation);
    }
}