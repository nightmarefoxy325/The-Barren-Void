using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuScene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Slot[] itemslots;
    public Slot[] weaponslots;
    public GameObject menu;
    public bool sceneloaded = true;
    public bool istaken;  //Item slot is currently in Use
    public string ItemType;


    [System.Serializable]
    public class Slot
    {
        public Button btn;
        public bool hasbeenused;
    }
    
    void Start()
    {
        for (int i=0;i<itemslots.Length;i++)
        {
            int index = i;

            itemslots[i].btn.onClick.AddListener(() => OnItemButtonClicked(index));
        }
        for (int i=0;i<weaponslots.Length;i++)
        {
            int index = i;
            weaponslots[i].btn.onClick.AddListener(() => OnWeaponButtonClicked(index));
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
    void OnWeaponButtonClicked(int i)
    {
        weaponslots[i].btn.image.color = Color.green;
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
