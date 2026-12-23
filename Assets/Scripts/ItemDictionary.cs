using System.Collections.Generic;
using UnityEngine;

public class ItemDictionary : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public List<Item> itemPrefabs; // List to hold the item data
    private Dictionary<int, GameObject> itemDictionary; // Dictionary to map item IDs to item data
    
    private void Awake()
    {
        itemDictionary = new Dictionary<int, GameObject>(); // Initialize the dictionary
       for(int i = 0; i < itemPrefabs.Count; i++)
        {
          if (itemPrefabs[i] != null)
          {
            itemPrefabs[i].ID = i + 1; // Assign a unique ID to each item prefab
          }
        }

        foreach(Item item in itemPrefabs)
        {
            itemDictionary[item.ID] = item.gameObject; // Add the item to the dictionary with its ID as the key
        }
    }

    // Update is called once per frame
    public GameObject GetItemPrefab(int id)
    {
       itemDictionary.TryGetValue(id, out GameObject itemPrefab); // Try to get the item prefab from the dictionary
       if (itemPrefab == null) {
            Debug.LogWarning($"Item with ID {id} not found in the dictionary."); // Log a warning if the item is not found
        }
        return itemPrefab; // Return the item prefab
    }
}
