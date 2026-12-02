using System.Collections.Generic;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GatherGame : Minigame
{

    public StringIntDictionary goal;
    public IntData timer;
    public int timerDuration;
    public TagsInZone tagsInZone;
    public UnityEvent onGameTick, onTimerEnd, onWin, onLoose, onStartGame, onEndGame;

    private Coroutine timerRoutine;
    private WaitForSeconds wfs = new WaitForSeconds(1f);
    private bool hasWon = false;
    private bool hasStarted = false;
    public override bool isActive { get; set; } = false;

    public override void StartGame()
    {
        if (hasStarted) return;
        hasStarted = true;
        isActive = true;
        onStartGame.Invoke();
        timer.value = timerDuration;
        timerRoutine = StartCoroutine(countdown());
        CheckIfWin(); // Check if all ingrediants are the before game starts

    }

    public override void EndGame()
    {
        if (!isActive) return;
        if (timerRoutine != null){
            StopCoroutine(timerRoutine);
        }
        isActive = false;
        onEndGame.Invoke();

    }

    public void CheckIfWin()
    {
        if (!isActive) return;
        if (!tagsInZone) return;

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

    private IEnumerator countdown()
    {
        while (timer.value > 0)
        {
            timer.value -= 1;
            onGameTick.Invoke();
            yield return wfs;
        }

        onTimerEnd.Invoke();

    }
}