using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuScene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Button[] itemslots;
    public Button[] weaponslots;
    public GameObject menu;
    public bool sceneloaded = true;
    void Start()
    {
        for (int i=0;i<itemslots.Length;i++)
        {
            int index = i;

            itemslots[i].onClick.AddListener(() => OnItemButtonClicked(index));
        }
        for (int i=0;i<weaponslots.Length;i++)
        {
            int index = i;
            weaponslots[i].onClick.AddListener(() => OnWeaponButtonClicked(index));
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnItemButtonClicked(int i)
    {
        itemslots[i].image.color = Color.red;
    }
    void OnWeaponButtonClicked(int i)
    {
        weaponslots[i].image.color = Color.green;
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
