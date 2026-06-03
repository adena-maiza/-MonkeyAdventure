using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoor : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.instance.bananaCount >= GameManager.instance.totalBananas)
            {
                SceneManager.LoadScene("LevelClear");
            }
            else
            {
                Debug.Log("Kumpulkan semua pisang dulu!");
            }
        }
    }
}