using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // 
    public Image[] tabImages;
    public GameObject[] pages; // Array to hold the tab images
    void Start()
    {
        ActivateTab(0); // Activate the first tab by default
    }

    // Update is called once per frame
    public void ActivateTab(int tabIndex)
    {
        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].SetActive(false);
            tabImages[i].color = Color.gray; // Inactive tab color
        }
        pages[tabIndex].SetActive(true);
        tabImages[tabIndex].color = Color.white; // Active tab color
    }
}
