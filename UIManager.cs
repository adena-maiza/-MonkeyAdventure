using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI bananaText;
    public TextMeshProUGUI livesText;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (GameManager.instance == null) return;

        scoreText.text = "Score: " + GameManager.instance.score;
        bananaText.text = "Pisang: " + GameManager.instance.bananaCount + "/" + GameManager.instance.totalBananas;
        livesText.text = "Nyawa: " + GameManager.instance.lives;
    }
}