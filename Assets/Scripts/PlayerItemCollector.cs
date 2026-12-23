using UnityEngine;

public class PlayerItemCollector : MonoBehaviour
{

    private InventoryController invC;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        invC = FindAnyObjectByType<InventoryController>();
    }

    // Update is called once per frame
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Item"))
        {
            Item item = collision.GetComponent<Item>(); // Get the Item component from the collided object
            if (item != null && !item.isCollected)
            {
                item.isCollected = true;
                bool itemAdded = invC.AddItem(collision.gameObject); // Attempt to add the item to the inventory
                //invC.AddItem(item); // Add the item to the inventory
                if (itemAdded)
                {
                    SoundEffectManager.Play("Collect");
                    Destroy(collision.gameObject); // Destroy the item object in the scene
                    item.PickUp(); // Call the PickUp method on the item
                    
                }
            }
        }
    }
}
