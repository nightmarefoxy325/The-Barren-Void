using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
//Attach to MenuManager for MainMenu processes 
public class MenuManager : MonoBehaviour
{
    [Header("GUI References")]
    [SerializeField]
    private GameObject howToPanel;

    private void Start()
    {
        howToPanel.SetActive(false);
        //Add the QuitButton listener
    }
    //Menu Manager handles: PlayGame -> GameScene
    public void PlayGame()
    {
        //Play makes the game in motion
        Time.timeScale = 1.0f;
        SceneManager.LoadScene("GameScene");
    }
    //Take the menu to HowTo
    public void OpenHowTo()
    {
        howToPanel.SetActive(true);
    }

    public void BackToMenu()
    {
        howToPanel.SetActive(false);
    }
    public void QuitGame()
    {
        //Debug.Log("Quitting Application. . .");
        Application.Quit();
    }
}
