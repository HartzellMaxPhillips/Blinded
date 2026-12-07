using UnityEngine;
using UnityEngine.Events;

public class ClickBehavior : MonoBehaviour
{
    public UnityEvent onMouseDown;

    void OnMouseDown()
    {
        onMouseDown.Invoke();
    }
}
