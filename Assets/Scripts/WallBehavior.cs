using UnityEngine;

public class WallBehavior : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    //This is a simple script since all it does is keep track of wall health
    private float health;
    void Start()
    {
        health = 100f;
    }

    // Update is called once per frame
    void Update()
    {
        if (health<=0f)
        {
            Destroy(gameObject);
        }
    }
}
