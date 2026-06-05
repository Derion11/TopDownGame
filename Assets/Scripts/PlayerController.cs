using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Pengaturan Pemain")]
    // Variabel ini akan muncul di Inspector agar anak-anak bisa mengubahnya nanti
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Camera cam;

    private Vector2 movement;
    private Vector2 mousePos;

    void Start()
    {
        // Mengambil referensi komponen secara otomatis saat game dimulai
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;
    }

    void Update()
    {
        // 1. Menerima Input dari Keyboard (W, A, S, D atau Panah)
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        // 2. Menerima Posisi Kursor Mouse di Layar
        mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
    }

    void FixedUpdate()
    {
        // 3. Menggerakkan Pemain
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);

        // 4. Memutar Pemain agar Menghadap Mouse
        Vector2 lookDir = mousePos - rb.position;
        float angle = Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg - 90f;
        rb.rotation = angle;
    }
}