using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemPopupUIController : MonoBehaviour
{

    public static ItemPopupUIController Instance { get; private set; } 
    public GameObject popupPanel; // Reference to the item popup UI panel
    public int maxPopups = 5; // Maximum distance at which the popup can be displayed
    public float popupDuration;

    private readonly Queue<GameObject> activePopups = new();
    // Singleton instance of the ItemPopupUIController
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this; // Set the singleton instance
        }
        else
        {
            Destroy(gameObject); // Destroy duplicate instances
        }
    }

    // Update is called once per frame
   public void ShowItemPickup(string itemName, Sprite itemIcon)
    {
        GameObject newPopup = Instantiate(popupPanel, transform); // Instantiate a new popup panel
        newPopup.GetComponentInChildren<TMP_Text>().text = $"{itemName}"; // Set the item name in the popup

        Image itemImage = newPopup.transform.Find("ItemIcon")?.GetComponent<Image>(); // Find the item icon image in the popup
        if (itemImage)
        {
            itemImage.sprite = itemIcon; // Set the item icon in the popup
        }

        activePopups.Enqueue(newPopup); // Add the new popup to the queue
        if (activePopups.Count > maxPopups)
        {
            GameObject oldPopup = activePopups.Dequeue(); // Remove the oldest popup from the queue
            Destroy(oldPopup); // Destroy the oldest popup
        }
        StartCoroutine(FadeOutAndDestroy(newPopup)); // Start the fade-out coroutine for the new popup

       
    }

    private IEnumerator FadeOutAndDestroy(GameObject popup)
    {
       yield return new WaitForSeconds(popupDuration); // Wait for the specified duration
       if (popup == null) yield break; // Exit if the popup is already destroyed

        CanvasGroup canvasGroup = popup.GetComponent<CanvasGroup>(); // Get the CanvasGroup component for fading
        for (float timePassed = 0f; timePassed < 1f; timePassed += Time.deltaTime)
        {
            if (popup == null) yield break;
            canvasGroup.alpha = 1f - timePassed; // Gradually reduce the alpha value for fading effect
            yield return null; // Wait for the next frame
        }

        Destroy(popup); // Destroy the popup after fading out
    }
}
