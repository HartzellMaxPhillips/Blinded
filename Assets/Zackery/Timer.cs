using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class Timer : MonoBehaviour
{

    public IntData timer;
    public UnityEvent onTick, onStart, onEnd, onCancel;
    private Coroutine timerRoutine;

    private WaitForSeconds wfs = new WaitForSeconds(1);

    public void StartTimer(int duration)
    {

        onStart.Invoke();
        timer.value = duration;
        timerRoutine = StartCoroutine(countdown());

    }

    public void EndTimer()
    {

        if (timerRoutine != null){
            StopCoroutine(timerRoutine);
        }

        onEnd.Invoke();

    }

    public void CancelTimer()
    {
        
        timer.value = 0;
        if (timerRoutine != null){
            StopCoroutine(timerRoutine);
        }

        onCancel.Invoke();

    }

    private IEnumerator countdown()
    {
        while (timer.value > 0)
        {
            timer.value -= 1;
            onTick.Invoke();
            yield return wfs;
        }

        onEnd.Invoke();

    }

}
