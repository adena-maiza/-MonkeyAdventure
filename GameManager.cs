using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int score = 0;
    public int bananaCount = 0;
    public int totalBananas = 4;
    public int lives = 3;
    public int currentLevel = 1; // Menyimpan level yang sedang dimainkan
    public string lastActiveScene = "SampleScene"; // Menyimpan nama scene terakhir

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // GameManager tidak hilang saat ganti scene
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    public void ResetGame()
    {
        // Reset semua data saat game over atau kembali ke menu
        score = 0;
        bananaCount = 0;
        lives = 3;
        currentLevel = 1;
        totalBananas = 4; // balik ke setting Level 1
    }

    public void ResetLevel()
    {
        // Fungsi ini HANYA untuk mereset pisang dan score saat MONYET MATI
        // NYAWA TIDAK BOLEH DI-RESET JADI 3 DI SINI!
        bananaCount = 0;
        score = 0;

        if (UIManager.instance != null)
            UIManager.instance.UpdateUI();
    }

    public void AddScore()
    {
        score += 10;
        bananaCount++;

        Debug.Log("Pisang: " + bananaCount + "/" + totalBananas);

        if (UIManager.instance != null)
            UIManager.instance.UpdateUI();
    }

    public void LoseLife()
    {
        lives--; // Nyawa berkurang 1 saat kena bom

        lastActiveScene = SceneManager.GetActiveScene().name;

        if (UIManager.instance != null)
            UIManager.instance.UpdateUI();

        if (lives <= 0)
        {
            // Nyawa benar-benar habis -> Game Over
            SceneManager.LoadScene("GameOver");
        }
        else
        {
            // Masih ada nyawa -> Ulangi level yang sama, nyawa berkurang (aman)
            ResetLevel();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void NextLevel()
    {
        // 1. Reset hitungan pisang dan score untuk level baru
        bananaCount = 0;
        score = 0;

        // 2. KEMBALIKAN NYAWA JADI 3 (Sesuai request: masing-masing level punya 3 nyawa!)
        lives = 3;

        if (UIManager.instance != null)
            UIManager.instance.UpdateUI();

        // 3. Pindah level berdasarkan angka currentLevel yang sedang berjalan
        if (currentLevel == 1)
        {
            currentLevel = 2;
            totalBananas = 6; // Target pisang level 2 jadi 6
            SceneManager.LoadScene("level2");
        }
        else if (currentLevel == 2)
        {
            currentLevel = 3;
            totalBananas = 8; // Target pisang level 3 jadi 8
            SceneManager.LoadScene("level3");
        }
        else
        {
            // Jika sudah selesai level 3 (Tamat), balik ke menu utama
            ResetGame();
            SceneManager.LoadScene("MainMenu");
        }
    }
}