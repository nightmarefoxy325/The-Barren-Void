using UnityEngine;

public class GameMusic : MonoBehaviour
{
    [SerializeField]
    private AudioClip[] tracks;
    [SerializeField]
    private AudioSource audioSource;
    private int trackIndex = 0;
    //Cache audioSource
    private void Awake()
    {
        audioSource = GetComponent<AudioSource>(); 
    }

    //Use update to cycle the tracks using modulo
    // Update is called once per frame
    void Update()
    {
        if(Time.timeScale == 0F)
        {
            return;
        }

        if (!audioSource.isPlaying && tracks.Length > 0)
        {
            audioSource.clip = tracks[trackIndex];
            audioSource.Play();
            //Loop around back to 0
            trackIndex = (trackIndex + 1) % tracks.Length;
        }
    }
}
