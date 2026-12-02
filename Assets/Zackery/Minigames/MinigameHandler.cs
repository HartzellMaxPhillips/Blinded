using UnityEngine;

// Call functions on Minigame Handler
public class MinigameHandler : MonoBehaviour
{
    
    public Minigame currentGame;

    public void StartMinigame(Minigame minigame)
    {
        if (currentGame) return;
        minigame.StartGame();
        currentGame = minigame;
    }

    public void EndMinigame()
    {
        if (!currentGame) return;
        if (currentGame.isActive)
        {
            currentGame.EndGame();
        }
        currentGame = null;
    }

}
