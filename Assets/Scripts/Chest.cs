using System.Collections.Generic;
using UnityEngine;

public class Chest : MonoBehaviour, IInteractable
{
    
    public bool isOpened { get; private set; }
    public string chestID { get; private set; }
    public List<GameObject> itemPrefabs; // Reference to the item prefab to be spawned when the chest is opened
    public Sprite openedSprite; // Sprite to display when the chest is opened

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        chestID ??= GlobalHelper.GenerateUniqueID(gameObject); // Generate a unique ID for the chest based on its position and scene

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool CanInteract()
    {
        return !isOpened; // The chest can be interacted with if it is not already opened
    }

    public void Interact()
    {
        if (!CanInteract())
        {
            return;
        }

        OpenChest();
    }

    private void OpenChest()
    {
        SetOpened(true); // Set the chest as opened
        SoundEffectManager.Play("Chest");
        if (itemPrefabs != null)
        {
            foreach (GameObject itemPrefab in itemPrefabs)
            {
                GameObject droppedItem = Instantiate(itemPrefab, transform.position + Vector3.down, Quaternion.identity);
                droppedItem.GetComponent<RectTransform>().localScale = 0.5f * Vector3.one; // Scale down the dropped item to half its original size
                droppedItem.GetComponent<BounceEffect>().StartBounce(); // Start the bounce effect on the dropped item
            }
        }
    }

    public void SetOpened(bool opened)
    {
        
        
        if (isOpened = opened) {
            GetComponent<SpriteRenderer>().sprite = openedSprite; // Change the sprite to the opened sprite

        }
    }
}
