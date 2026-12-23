using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class HotbarController : MonoBehaviour
{

    public GameObject hotbarPanel;
    public GameObject slotPrefab;
    public int numberOfSlots = 10; // Number of slots in the hotbar
    private ItemDictionary itemDictionary;

    public int selectedHotbarIndex = 0;
    private Key[] hotbarKeys; // Reference to the ItemDictionary script
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public PlayerMovement target;
   

    
    private void Awake()
    {
        if (target == null)
            target = FindAnyObjectByType<PlayerMovement>();
        itemDictionary = FindAnyObjectByType<ItemDictionary>(); // Find the ItemDictionary in the scene
        hotbarKeys = new Key[numberOfSlots]; // Initialize the hotbar keys array
        for (int i = 0; i < numberOfSlots; i++)
        {
            hotbarKeys[i] = i < 9 ? (Key)((int)Key.Digit1 + i) : Key.Digit0; // Assign keys 1-0 to the hotbar slots
            //GameObject slot = Instantiate(slotPrefab, hotbarPanel.transform); // Instantiate a new slot prefab
            //slot.name = $"Slot {i + 1}"; // Name the slot for clarity
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < numberOfSlots; i++)
        {
            if (Keyboard.current[hotbarKeys[i]].wasPressedThisFrame)
            {
                SelectItem(i);
                //UseItemSlot(i); // Call the method to use the item in the corresponding hotbar slot
                Debug.Log($"Hotbar slot {i + 1} pressed."); // Log which hotbar slot was pressed
                Slot slot = hotbarPanel.transform.GetChild(i).GetComponent<Slot>(); // Get the Slot component from the hotbar slot
                if (slot.currentItem != null)
                {
                    Item item = slot.currentItem.GetComponent<Item>(); // Get the Item component from the current item
                    if (item != null)
                    {
                        if (item.isWeapon)
                        {
                            target.normalAttackName = item.name;
                        }
                    }
                }
                // Here you can add logic to use the item in the corresponding hotbar slot
            }

            if (Keyboard.current.xKey.wasPressedThisFrame) // Check if the 'U' key is pressed for the first hotbar slot
            {
                UseItemSlot(selectedHotbarIndex); // Call the method to use the item in the corresponding hotbar slot
                Debug.Log($"Hotbar slot {selectedHotbarIndex + 1} Item was used."); // Log which hotbar slot was pressed
                // Here you can add logic to use the item in the corresponding hotbar slot
            }

        }
    }

    void SelectItem(int index)
    {
        for (int i = 0; i < numberOfSlots; i++) {
            Slot slot = hotbarPanel.transform.GetChild(i).GetComponent<Slot>(); // Get the Slot component from the hotbar slot
            CanvasGroup canvas = slot.GetComponent<CanvasGroup>(); // Get the CanvasGroup component from the slot
            canvas.alpha = i == index ? 1f : 0.8f; // Set the alpha of the selected slot to fully visible
            selectedHotbarIndex = index; // Update the selected hotbar index
        }
    }
    void UseItemSlot(int index)
    {
        Slot slot = hotbarPanel.transform.GetChild(index).GetComponent<Slot>(); // Get the Slot component from the hotbar slot
        if (slot.currentItem != null)
        {
            Item item = slot.currentItem.GetComponent<Item>(); // Get the Item component from the current item
            if (item != null)
            {
                Debug.Log($"Using item: {item.Name}"); // Log the name of the item being used
                item.Use(); // Call the Use method on the item
            }
        }
    }

    public List<InventorySaveData> GetHotBarData()
    {
        List<InventorySaveData> invData = new List<InventorySaveData>(); // Create a new list to hold the inventory data
        foreach(Transform slotTransform in hotbarPanel.transform)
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

    public void SetHotbarItems(List<InventorySaveData> invData)
    {
        foreach(Transform child in hotbarPanel.transform)
        {
            Destroy(child.gameObject); // Destroy all existing slot GameObjects in the inventory panel
        }

        for(int i=0; i<numberOfSlots; i++)
        {
            Instantiate(slotPrefab, hotbarPanel.transform); // Instantiate a new slot GameObject in the hotbar panel
            
        }
        foreach(InventorySaveData data in invData)
        {
           if (data.slotIndex < numberOfSlots)
            {
                Slot slot = hotbarPanel.transform.GetChild(data.slotIndex).GetComponent<Slot>(); // Get the Slot component from the specified slot index
            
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
}
