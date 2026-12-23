using System.Collections.Generic;
using UnityEngine;

public class GameGlobals
{
    public static float globalScale = 0.5f;
}


public class InventoryController : MonoBehaviour
{

    private ItemDictionary itemDictionary; // Reference to the ItemDictionary script

    public GameObject inventoryPanel; // Reference to the inventory UI GameObject
    public GameObject slotPrefab; // Reference to the inventory slot prefab
    public int slotCount; // Number of slots in the inventory
    public GameObject[] itemsPrefabs; // Array to hold the slot GameObjects
    public UnityEngine.UI.GridLayoutGroup gridLayoutGroup; // Reference to the GridLayoutGroup component
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        itemDictionary = FindAnyObjectByType<ItemDictionary>(); // Find the ItemDictionary script in the scene
        float rows = Mathf.Ceil((float)slotCount / 3) - 1; // Calculate the number of rows based on the slot count
        //gridLayoutGroup.spacing = new Vector2(800 / rows, 100); // Set the spacing between slots
        /*
        for (int i = 0; i < slotCount; i++)
        {
            Slot slot = Instantiate(slotPrefab, inventoryPanel.transform).GetComponent<Slot>(); // Instantiate a new slot
            if (i < itemsPrefabs.Length)
            {
                GameObject item = Instantiate(itemsPrefabs[i], slot.transform); // Assign the item prefab to the slot
                item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Center the item in the slot
                slot.currentItem = item; // Set the current item in the slot
            }
        }
        */
    }

    public List<InventorySaveData> GetInventoryData()
    {
        List<InventorySaveData> invData = new List<InventorySaveData>(); // Create a new list to hold the inventory data
        foreach(Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>(); // Get the Slot component from the slot GameObject
            if (slot.currentItem != null)
            {
                Item item = slot.currentItem.GetComponent<Item>(); // Get the Item component from the current item
                invData.Add(new InventorySaveData { itemID = item.ID, slotIndex = slotTransform.GetSiblingIndex() }); // Add the item ID and slot index to the inventory data list
            }
        }
        return invData; // Return the inventory data list
    }

    public void SetInventoryItems(List<InventorySaveData> invData)
    {
        foreach(Transform child in inventoryPanel.transform)
        {
            Destroy(child.gameObject); // Destroy all existing slot GameObjects in the inventory panel
        }

        for(int i=0; i<slotCount; i++)
        {
            Instantiate(slotPrefab, inventoryPanel.transform); // Instantiate a new slot GameObject in the inventory panel
            
        }
        foreach(InventorySaveData data in invData)
        {
           if (data.slotIndex < slotCount)
            {
                Slot slot = inventoryPanel.transform.GetChild(data.slotIndex).GetComponent<Slot>(); // Get the Slot component from the specified slot index
            
                GameObject itemPrefab = itemDictionary.GetItemPrefab(data.itemID); // Get the item prefab from the ItemDictionary using the item ID}
                if (itemPrefab != null)
                {
                    GameObject item = Instantiate(itemPrefab, slot.transform); // Instantiate the item prefab in the slot
                    item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Center the item in the slot
                    slot.currentItem = item; // Set the current item in the slot
                }
            }
        }
    }

    public bool AddItem(GameObject itemPrefab)
    {
        foreach(Transform slotTransform in inventoryPanel.transform)
        {
            Slot slot = slotTransform.GetComponent<Slot>(); // Get the Slot component from the slot GameObject
            if (slot.currentItem == null)
            {
                GameObject item = Instantiate(itemPrefab, slotTransform); // Instantiate the item prefab in the empty slot
                item.GetComponent<RectTransform>().localScale = Vector3.one; // Reset the scale of the item to its original size
                item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Center the item in the slot
                slot.currentItem = item; // Set the current item in the slot
                return true; // Return true indicating that the item was successfully added
            }
        }
        Debug.Log("Inventory is Full");
        return false; // Return false indicating that the item was not added
    }

    
}
