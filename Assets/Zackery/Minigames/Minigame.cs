using UnityEngine;


// Call functions on Minigame Handler
public abstract class Minigame : MonoBehaviour
{
    public abstract void StartGame();
    public abstract void EndGame();
    public abstract bool isActive { get; set; }

}
