using UnityEngine;
using TMPro;

public class GemManager : MonoBehaviour
{
    public int gemsCollected = 0;
    public int zombiesKilled = 0;

    public TMP_Text gemText;        // your gem counter text
    public TMP_Text messageText;    // your separate canvas message text

    public void AddGem()
    {
        gemsCollected++;
        UpdateGemUI();

        if (gemsCollected >= 30)
        {
            ShowMessage("CONGRATULATIONS! YOU WIN!");
            Win();
        }
    }

    public void AddZombieKill()
    {
        zombiesKilled++;
    }

    public void GameOver()
    {
        Time.timeScale = 0;
        ShowMessage("GAME OVER — Zombie killed you!");
        Debug.Log("GAME OVER — Zombie killed you!");
    }

    public void Win()
    {
        Time.timeScale = 0;
        Debug.Log("YOU WIN — All 30 gems collected!");
    }

    void UpdateGemUI()
    {
        gemText.text = $"Gems Collected: {gemsCollected}/30";
    }

    void ShowMessage(string msg)
    {
        if (messageText != null)
        {
            messageText.text = msg;

            // Make text visible
            Color c = messageText.color;
            c.a = 1f;
            messageText.color = c;
        }
    }
}
