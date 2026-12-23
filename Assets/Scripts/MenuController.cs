using UnityEngine;
using UnityEngine.InputSystem;

public class MenuController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject menuCanvas; 
    void Start()
    {
        menuCanvas.SetActive(false); // Ensure the menu is hidden at the start
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {

            if (!menuCanvas.activeSelf && PauseController.isGamePaused)
            {
               return;
            }
            
            menuCanvas.SetActive(!menuCanvas.activeSelf);

            PauseController.SetPause(menuCanvas.activeSelf); // Pause the game when the menu is active
        }
    }
}
