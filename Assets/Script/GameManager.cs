using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int gemsCollected = 0;
    public int zombiesKilled = 0;

    public void AddGem()
    {
        gemsCollected++;
        if (gemsCollected >= 30)
        {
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
        Debug.Log("GAME OVER — Zombie killed you!");
    }

    public void Win()
    {
        Time.timeScale = 0;
        Debug.Log("YOU WIN — All 30 gems collected!");
    }
}
   
