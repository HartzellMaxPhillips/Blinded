using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// Call functions on Minigame Handler
public class MinigameHandler : MonoBehaviour
{
    
    public Minigame currentGame;
    public List<Minigame> minigamesInOrder;
    public int currentIndex = 0;
    public UnityEvent onStartGame, onEndGame;

    public void StartMinigame(Minigame minigame)
    {
        if (currentGame) return;

        currentGame = minigame;
        minigame.StartGame();
        
        onStartGame.Invoke();
        
    }

    public void EndMinigame()
    {
        if (!currentGame) return;

        currentGame.EndGame();

        currentGame = null;
    }

    public void StartNextMinigame()
    {
        if (currentGame) return;
        if (currentIndex >= minigamesInOrder.Count) return;

        Minigame nextGame = minigamesInOrder[currentIndex];
        currentIndex++;

        StartMinigame(nextGame);
    }

}
