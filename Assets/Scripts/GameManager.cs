using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Penting untuk me-restart Level

public class GameManager : MonoBehaviour
{
    // Mencegah game me-restart berulang kali jika dipanggil lebih dari sekali
    bool gameHasEnded = false;

    // Jeda waktu sebelum level dimuat ulang (dalam detik)
    public float restartDelay = 1.5f;

    public void GameOver()
    {
        if (gameHasEnded == false)
        {
            gameHasEnded = true;
            Debug.Log("Pemain Mati! Mengulang game...");

            // Menjalankan fungsi Restart dengan jeda waktu
            Invoke("Restart", restartDelay);
        }
    }

    void Restart()
    {
        // Memuat ulang Scene (Arena) yang sedang aktif saat ini
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}