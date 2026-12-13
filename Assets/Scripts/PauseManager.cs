using UnityEngine;
using UnityEngine.SceneManagement;
//Attach to GameManager, to easily handle the pause
public class PauseManager : MonoBehaviour
{
    [SerializeField]
    private GameObject pausePanel;
    private bool isPaused;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pausePanel.SetActive(false);
        isPaused = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.P) && !isPaused)
        {
            isPaused = true;
            pausePanel.SetActive(isPaused);
            Time.timeScale = 0.0f;
            AudioListener.pause = true;
        }
    }
    public void ResumeGame()
    {
        //Start game back up
        pausePanel.SetActive(false);
        Time.timeScale = 1.0f;
        AudioListener.pause = false;
        isPaused = false;
    }
    public void ReturnToMain()
    {
        //Return to MainMenu
        Time.timeScale = 1.0f;
        AudioListener.pause = false;
        SceneManager.LoadScene("MainMenu");
    }
}
