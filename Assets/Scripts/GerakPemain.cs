using UnityEngine;
using UnityEngine.InputSystem;

public class GerakPemain : MonoBehaviour
{
    [Header("Pengaturan Gerak")]
    public float kecepatanJalan = 7f;
    public float kekuatanLompat = 13f;

    [Header("Pengaturan Dash")]
    public float kecepatanDash = 20f;
    public float durasiDash = 0.15f;
    public float jedaDash = 0.6f;

    [Header("Cek Tanah")]
    public Transform titikCekTanah;
    public float radiusCek = 0.15f;
    public LayerMask layerTanah;

    private Rigidbody2D rb;
    private float arahGerak;
    private float arahHadap = 1f;
    private bool sedangDiTanah;
    private bool inginLompat;

    private float gravitasiAwal;
    private bool sedangDash;
    private float waktuSelesaiDash;
    private float waktuBisaDashBerikutnya;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        gravitasiAwal = rb.gravityScale;
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        arahGerak = 0f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
            arahGerak -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
            arahGerak += 1f;

        // Mengingat arah terakhir yang dipilih pemain untuk arah dash
        if (!sedangDash && arahGerak != 0f)
        {
            arahHadap = arahGerak;
        }

        if (titikCekTanah != null)
        {
            sedangDiTanah = Physics2D.OverlapCircle(titikCekTanah.position, radiusCek, layerTanah);
        }

        // Saat sedang melesat, abaikan input lompat atau dash tambahan
        if (sedangDash) return;

        if (Keyboard.current.leftShiftKey.wasPressedThisFrame && Time.time >= waktuBisaDashBerikutnya)
        {
            sedangDash = true;
            inginLompat = false;
            waktuSelesaiDash = Time.time + durasiDash;
            waktuBisaDashBerikutnya = Time.time + jedaDash;
            return;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame && sedangDiTanah)
        {
            inginLompat = true;
        }
    }

    private void FixedUpdate()
    {
        if (sedangDash)
        {
            // Matikan gravitasi sesaat agar dash meluncur lurus mendatar
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(arahHadap * kecepatanDash, 0f);

            if (Time.time >= waktuSelesaiDash)
            {
                sedangDash = false;
                rb.gravityScale = gravitasiAwal;
                rb.linearVelocity = Vector2.zero;
            }
            return;
        }

        rb.linearVelocity = new Vector2(arahGerak * kecepatanJalan, rb.linearVelocity.y);

        if (inginLompat)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, kekuatanLompat);
            inginLompat = false;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (titikCekTanah == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(titikCekTanah.position, radiusCek);
    }
}
