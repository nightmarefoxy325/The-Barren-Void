using UnityEngine;

public class WallBehavior : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    //This is a simple script since all it does is keep track of wall health
    //Switch to a timer, and placed on players rotation {DS}
    void Start()
    {
        //60 seconds of a wall
        Destroy(this.gameObject, 60f);
    }
}
