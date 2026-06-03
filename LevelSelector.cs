using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelector : MonoBehaviour
{
    public void PilihLevel(int levelKe)
    {
        // Kita paksa reset data lewat GameManager jika ada
        if (GameManager.instance != null)
        {
            GameManager.instance.ResetGame();
        }

        // Langsung pindah scene berdasarkan angka tombol
        if (levelKe == 1)
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.currentLevel = 1;
                GameManager.instance.totalBananas = 4;
            }
            SceneManager.LoadScene("SampleScene");
        }
        else if (levelKe == 2)
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.currentLevel = 2;
                GameManager.instance.totalBananas = 6;
            }
            SceneManager.LoadScene("level2");
        }
        else if (levelKe == 3)
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.currentLevel = 3;
                GameManager.instance.totalBananas = 8;
            }
            SceneManager.LoadScene("level3");
        }
    }
}