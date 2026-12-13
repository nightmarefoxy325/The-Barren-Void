using TMPro;
using UnityEngine;

public class PointsBehavior : MonoBehaviour
{
    public int points = 0;
    public TMP_Text pointsdisp;
    //Static finalScore to pass to GameOver
    public static int finalScore;
    void Start()
    {
        finalScore = 0;
        pointsdisp.text = 0.ToString("F0");
    }

    // Update is called once per frame
    void Update()
    {
        pointsdisp.text = points.ToString("F0");
        finalScore = points;
    }
}
