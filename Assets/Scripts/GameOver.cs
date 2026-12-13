using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOver : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TMP_Text pointsdisp;
    void Start()
    {
        //pointsscript = FindAnyObjectByType<PointsBehavior>();
        //if (!pointsscript)
        //{
        //    pointsdisp.text = "DEBUG ERROR: POINTS FOLDER NOT LOADED";
        //}
        //else
        //{
        //    if (pointsscript.points != 0)
        //    {
        //        pointsdisp.text = pointsscript.points.ToString("F0");
        //    }
        //    else
        //    {
        //        pointsdisp.text = 0.ToString("F0");
        //    }
        //}
        //Static cast to string
        pointsdisp.text = "Final Score: " + PointsBehavior.finalScore.ToString("F0");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void PlayAgain()
    {
        SceneManager.LoadScene("GameScene");
    }
    public void Exit()
    {
        Application.Quit();
    }
}
