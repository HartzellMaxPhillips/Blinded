using UnityEngine;
using UnityEngine.Events;
public class SimplePauseBehavior : MonoBehaviour
{
    public bool pauseOnStart = false;
    

    public GameObject pauseMenuUI;
    public GameObject notPausedUI;
    public bool isPaused = false;
    public bool get_input = true;
    private bool inputPauseDown = false;
    public UnityEvent onPause, onResume;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(pauseOnStart)
        {
            Pause();
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        if(get_input){
        getInput();


        if(inputPauseDown)
        {
            if(isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
        }
    }
    private void getInput()
    {
        
        inputPauseDown = Input.GetKeyDown(KeyCode.Escape);
        
    }

    public void Resume()
    {
        if (pauseMenuUI != null)
            pauseMenuUI.SetActive(false);
        if (notPausedUI != null)
            notPausedUI.SetActive(true);
        Time.timeScale = 1f;
        isPaused = false;
        onResume.Invoke();
    }
    public void Pause()
    {
        if (pauseMenuUI != null)
            pauseMenuUI.SetActive(true);
        if (notPausedUI != null)
            notPausedUI.SetActive(false);
        Time.timeScale = 0f;
        isPaused = true;
        onPause.Invoke();
    }
}
