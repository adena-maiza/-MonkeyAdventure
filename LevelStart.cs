using UnityEngine;

public class LevelStart : MonoBehaviour
{
    public int totalBananas;

    void Start()
    {
        GameManager.instance.ResetLevel();
        GameManager.instance.totalBananas = totalBananas;
    }
}