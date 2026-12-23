using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData 
{
   public Vector3 playerPosition; // Variable to store the player's position

   public List<InventorySaveData> inventoryData; // List to store the inventory data
    public List<InventorySaveData> hotbarData; // List to store the hotbar data
    public List<ChestSaveData> chestSaveData; // List to store the chest data

   // public List<EnemySaveData> enemySaveData;

}

[System.Serializable]

public class ChestSaveData
{
    public string chestID; // Variable to store the unique ID of the chest
    public bool isOpened; // Variable to store whether the chest is opened
}

[System.Serializable]
public class EnemySaveData
{
    public string ID; // Variable to store the unique ID of the chest
    public bool isDead; // Variable to store whether the chest is opened
}