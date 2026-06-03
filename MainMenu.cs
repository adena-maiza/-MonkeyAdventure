using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        // Ubah dari "SampleScene" menjadi "LevelSelect"
        SceneManager.LoadScene("LevelSelect");
    }
}