using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class SaveController : MonoBehaviour
{

    private Chest[] chests;
    private string saveLocation; // Variable to store the path of the save file
    private InventoryController inventoryController; // Reference to the InventoryController script
    private HotbarController hotbarController; // Reference to the HotbarController script

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitializeComponents(); // Initialize components and set up the save location
        
        LoadGame(); // Load the game data when the game starts
    }

    private void InitializeComponents()
    {
        Debug.Log("Persistent Data Path: " + Application.persistentDataPath); // Log the persistent data path for debugging
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json"); // Set the save file path
        inventoryController = FindAnyObjectByType<InventoryController>(); // Find the InventoryController script in the scene
        hotbarController = FindAnyObjectByType<HotbarController>();   
        chests = FindObjectsByType<Chest>(); // Find all Chest objects in the scene
    }

    // Update is called once per frame
   public void SaveGame()
    {
        SaveData saveData = new SaveData
        {

            playerPosition = GameObject.FindWithTag("Player").transform.position, // Log the player's position for debugging
            inventoryData = inventoryController.GetInventoryData(), // Get the inventory data
            hotbarData = hotbarController.GetHotBarData(), // Get the hotbar data
            chestSaveData = GetChestsState() // Get the chest data
        };
        Debug.Log("Player Position Saved: " + saveData.playerPosition); // Log the player's position for debugging
        Debug.Log("Saving game at: " + saveLocation); // Log the save location for debugging
        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData)); // Write the save data to the file
    }

    private List<ChestSaveData> GetChestsState()
    {
        List<ChestSaveData> chestStates = new List<ChestSaveData>();
        foreach (Chest chest in chests)
        {
            ChestSaveData chestData = new ChestSaveData
            {
                chestID = chest.chestID,
                isOpened = chest.isOpened
            };
            chestStates.Add(chestData); // Add the chest state to the list
        }
        return chestStates;
            
    }

    public void LoadGame()
    {
        if (File.Exists(saveLocation))
        {
            Debug.Log("Loading game from: " + saveLocation); // Log the load location for debugging
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation)); // Read the save data from the file
            GameObject.FindWithTag("Player").transform.position = saveData.playerPosition; // Set the player's position
            inventoryController.SetInventoryItems(saveData.inventoryData); // Set the inventory items
            hotbarController.SetHotbarItems(saveData.hotbarData); // Set the hotbar items
            LoadChestsState(saveData.chestSaveData); // Load the chest states
        } else
        {
            Debug.Log("Save file not found. Creating new save file."); // Log for debugging
            SaveGame(); // If the save file doesn't exist, create a new one
            inventoryController.SetInventoryItems(new List<InventorySaveData>()); // Set the inventory items
            hotbarController.SetHotbarItems(new List<InventorySaveData>()); // Set the hotbar items
        }
    }

    private void LoadChestsState(List<ChestSaveData> chestStates)
    {
        foreach (Chest chest in chests)
        {
            ChestSaveData chestSaveData = chestStates.FirstOrDefault(c => c.chestID == chest.chestID); // Find the corresponding chest state by ID
            if (chestSaveData != null)
            {
                chest.SetOpened(chestSaveData.isOpened); // Set the chest's opened state based on the saved data
            }
        }
    }
}
