using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [Header("Pengaturan Menembak")]
    public Transform firePoint;
    public GameObject bulletPrefab;
    public float bulletForce = 20f;

    [Header("Suara")]
    public AudioClip shootSound; // Wadah untuk kaset suara tembakan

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
        // Memainkan suara tembakan tepat di posisi pemain
        if (shootSound != null)
        {
            AudioSource.PlayClipAtPoint(shootSound, Camera.main.transform.position);
        }

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // 2. Mengambil komponen fisika dari peluru yang baru saja dicetak
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        // 3. Mendorong peluru lurus ke depan (sumbu Y lokal dari FirePoint) dengan kekuatan penuh seketika (Impulse)
        rb.AddForce(firePoint.up * bulletForce, ForceMode2D.Impulse);
    }
}