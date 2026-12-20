using UnityEngine;
using UnityEngine.InputSystem;

public class GerakPemain : MonoBehaviour
{
    [Header("Pengaturan Gerak")]
    public float kecepatanJalan = 7f;
    public float kekuatanLompat = 13f;

    [Header("Cek Tanah")]
    public Transform titikCekTanah;
    public float radiusCek = 0.15f;
    public LayerMask layerTanah;

    private Rigidbody2D rb;
    private float arahGerak;
    private bool sedangDiTanah;
    private bool inginLompat;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        // Membaca tombol A / panah kiri dan D / panah kanan
        arahGerak = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            arahGerak -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            arahGerak += 1f;

        // Mengecek apakah lingkaran kecil di bawah kaki menyentuh Layer Tanah
        if (titikCekTanah != null)
        {
            sedangDiTanah = Physics2D.OverlapCircle(titikCekTanah.position, radiusCek, layerTanah);
        }

        // Mencatat perintah lompat ketika Spasi baru ditekan saat di tanah
        if (Keyboard.current.spaceKey.wasPressedThisFrame && sedangDiTanah)
        {
            inginLompat = true;
        }
    }

    private void FixedUpdate()
    {
        // Menggerakkan pemain ke kiri/kanan tanpa mengubah kecepatan jatuh (sumbu Y)
        rb.linearVelocity = new Vector2(arahGerak * kecepatanJalan, rb.linearVelocity.y);

        // Menjalankan lompatan ke atas
        if (inginLompat)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, kekuatanLompat);
            inginLompat = false;
        }
    }

    // Menggambar lingkaran kuning bantu di tab Scene
    private void OnDrawGizmosSelected()
    {
        if (titikCekTanah == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(titikCekTanah.position, radiusCek);
    }
}
