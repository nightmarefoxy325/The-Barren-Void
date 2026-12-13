using UnityEngine;
using UnityEngine.SceneManagement;
//Attach: MenuMusic to loop the track and destroy appropriately
public class MenuMusic : MonoBehaviour
{
    //Instance to prevent multiples
    private static MenuMusic instance;
    private void Awake()
    {
        if(instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(this.gameObject);
    }
    //Subscribe and Unsubscribe to listening to sceneLoading
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if(scene.name == "GameScene")
        {
            Destroy(this.gameObject);
        }
    }    
}
