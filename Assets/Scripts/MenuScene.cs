using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuScene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Slot[] itemslots;
    public GameObject menu;
    public bool sceneloaded = true;
    public bool istaken;  //Item slot is currently in Use
    public string ItemType;


    [System.Serializable]
    public class Slot
    {
        public Button btn;
        public bool hasbeenused;
        public int id; //this will be used to determine how we find what type of item we are dealing with

        //1-Medkit
        //2-Battery
        //3-Hammer
        //4-Welder
        //5-Turret
    }
    
    void Start()
    {
        for (int i=0;i<itemslots.Length;i++)
        {
            int index = i;

            itemslots[i].btn.onClick.AddListener(() => OnItemButtonClicked(index));
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnItemButtonClicked(int i)
    {
        itemslots[i].btn.image.color = Color.red;
        itemslots[i].hasbeenused = false;  //slot is open again
    }
    public void ShowMenu()
    {
        menu.SetActive(true);
    }
    public void CloseMenu()
    {
        menu.SetActive(false);
    }
}
