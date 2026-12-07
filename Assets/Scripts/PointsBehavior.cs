using TMPro;
using UnityEngine;

public class PointsBehavior : MonoBehaviour
{
    public int points = 0;
    public TMP_Text pointsdisp;
    
    void Start()
    {
        pointsdisp.text = 0.ToString("F0");
    }

    // Update is called once per frame
    void Update()
    {
        pointsdisp.text = points.ToString("F0");
    }
}
