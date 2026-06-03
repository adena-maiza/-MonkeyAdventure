using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        // Dicek apakah yang masuk trigger adalah Player
        if (other.CompareTag("Player"))
        {
            // Cek apakah semua pisang sudah dikumpulkan
            if (GameManager.instance.bananaCount >= GameManager.instance.totalBananas)
            {
                // Kalau sudah, pindah ke scene LevelClear
                SceneManager.LoadScene("LevelClear");
            }
            // Kalau belum, player tidak bisa masuk pintu
        }
    }
}