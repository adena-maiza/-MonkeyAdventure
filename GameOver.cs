using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    void Start()
    {
        Time.timeScale = 1f; // Kembalikan waktu game menjadi normal
    }

    public void PlayAgain()
    {
        if (GameManager.instance != null)
        {
            // Kembalikan nyawa menjadi 3 lagi untuk mengulang
            GameManager.instance.lives = 3;
            GameManager.instance.ResetLevel();

            // Ambil nama scene terakhir tempat player mati
            string sceneTarget = GameManager.instance.lastActiveScene;

            // Load scene secara otomatis sesuai tempat matinya
            SceneManager.LoadScene(sceneTarget);
        }
        else
        {
            // Jaga-jaga kalau GameManager hilang, balik ke awal
            SceneManager.LoadScene("SampleScene");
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