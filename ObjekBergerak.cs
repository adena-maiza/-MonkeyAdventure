using UnityEngine;

public class ObjekBergerak : MonoBehaviour
{
    public float jarakGerak = 2f;
    public float kecepatan = 2f;
    public bool gerakHorizontal = true;

    private Vector3 posisiAwal;
    private int arah = 1;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        posisiAwal = transform.position;
        // Mengambil komponen SpriteRenderer dari objek ular
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (gerakHorizontal)
        {
            // Gerak Kanan - Kiri
            transform.Translate(Vector2.right * arah * kecepatan * Time.deltaTime);

            if (Vector3.Distance(posisiAwal, transform.position) >= jarakGerak)
            {
                arah *= -1; // Balik arah gerak
                posisiAwal = transform.position;

                // --- KODE BARU UNTUK BALIK BADAN ---
                if (spriteRenderer != null)
                {
                    // Menyalakan atau mematikan fitur FlipX pada Sprite Renderer
                    spriteRenderer.flipX = (arah == -1);
                }
                // -----------------------------------
            }
        }
        else
        {
            // Gerak Atas - Bawah (Untuk Bom, tidak perlu balik badan)
            transform.Translate(Vector2.up * arah * kecepatan * Time.deltaTime);

            if (Vector3.Distance(posisiAwal, transform.position) >= jarakGerak)
            {
                arah *= -1;
                posisiAwal = transform.position;
            }
        }
    }
}