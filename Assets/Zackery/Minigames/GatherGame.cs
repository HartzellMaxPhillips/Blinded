using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GatherGame : Minigame
{

    public StringIntDictionary goal;
    public TagsInZone tagsInZone;
    public UnityEvent onWin, onLoose, onStartGame, onEndGame;
    private bool hasWon = false;
    private bool isActive = false;

    public override void StartGame()
    {
        if (isActive) return;

        isActive = true;
        hasWon = false;
        onStartGame.Invoke();

        CheckIfWin(); // Check if all ingrediants are already there before game starts

    }

    public override void EndGame()
    {
        if (!isActive) return;

        if (!hasWon)
        {
            onLoose.Invoke();
        }

        isActive = false;
        onEndGame.Invoke();

    }

    public void CheckIfWin()
    {
        if (!tagsInZone) return;
        if (!isActive) return;

        foreach (KeyValuePair<string, int> entry in goal.dictionary)
        {
            
            if (!(tagsInZone.itemCount.ContainsKey(entry.Key) && tagsInZone.itemCount[entry.Key] >= entry.Value))
            {
                Debug.Log("Not enough");
                return;
            }

        }

        if (hasWon == false)
        {
            hasWon = true;
            Debug.Log("WIN");  
            onWin.Invoke();
        }

    }

}