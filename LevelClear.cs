using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelClear : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI bananaText;

    void Start()
    {
        // Supaya waktu di dalam game jalan lagi (tidak freeze) saat masuk halaman clear
        Time.timeScale = 1f;

        if (scoreText != null && GameManager.instance != null)
            scoreText.text = "Score: " + GameManager.instance.score;

        if (bananaText != null && GameManager.instance != null)
            bananaText.text = "Pisang: " + GameManager.instance.bananaCount +
                              "/" + GameManager.instance.totalBananas;
    }

    public void NextLevel()
    {
        if (GameManager.instance != null)
        {
            // Panggil NextLevel milik GameManager yang otomatis ngasih 3 nyawa baru
            GameManager.instance.NextLevel();
        }
    }

    public void RestartLevel()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.ResetLevel();
            int levelSekarang = GameManager.instance.currentLevel;

            if (levelSekarang == 1) SceneManager.LoadScene("SampleScene");
            else if (levelSekarang == 2) SceneManager.LoadScene("level2");
            else if (levelSekarang == 3) SceneManager.LoadScene("level3");
        }
    }

    public void GoToMenu()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.ResetGame();
        }
        SceneManager.LoadScene("MainMenu");
    }
}