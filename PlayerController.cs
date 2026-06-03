using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    private Rigidbody2D rb;
    private bool isGrounded = false;
    private Vector3 originalScale; // originalscale menyimpan ukurn asli player

    public Transform groundCheck;         // Titik pengecekan tanah (child object)
    public float groundCheckRadius = 0.2f; // Radius pengecekan
    public LayerMask groundLayer;        // Layer yang dianggap tanah

    private Animator anim; // Untuk animasi (opsional)

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>(); // Opsional, tidak error kalau tidak ada

        originalScale = transform.localScale;

        // ====================================================================
        // TAMBAHAN BARU: Memaksa UI memperbarui teks nyawa asli saat level dimulai
        // ====================================================================
        if (UIManager.instance != null)
        {
            UIManager.instance.UpdateUI();
        }
    }

    void Update()
    {
        // Cek apakah player menyentuh tanah
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        // Gerak kiri kanan
        float move = 0f;
        if (Input.GetKey(KeyCode.A)) move = -1f;
        if (Input.GetKey(KeyCode.D)) move = 1f;

        rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);

        // Flip karakter sesuai arah 
        // agar tidak membesar
        if (move > 0)
        {
            transform.localScale = new Vector3(
                Mathf.Abs(originalScale.x),
                originalScale.y,
                originalScale.z
            );
        }
        else if (move < 0)
        {
            transform.localScale = new Vector3(
                -Mathf.Abs(originalScale.x),
                originalScale.y,
                originalScale.z
            );
        }

        // Lompat hanya kalau di tanah
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // Membuat jatuh lebih cepat agar tidak terasa melayang
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * 2f * Time.deltaTime;
        }

        // Update animasi kalau ada
        if (anim != null)
        {
            anim.SetBool("isRunning", move != 0);
            anim.SetBool("isGrounded", isGrounded);
        }
    }
}