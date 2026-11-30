using UnityEngine;

public class MinigameHandler : MonoBehaviour
{
    
    private Minigame activeMinigame;
    
    public void StartMinigame(Minigame minigame)
    {
        if (activeMinigame != null) return; // game already active

        activeMinigame = minigame;
        minigame.StartGame();

    }

}
