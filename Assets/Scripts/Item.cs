using UnityEngine;
using UnityEngine.UI;

public class Item : MonoBehaviour
{
   public int ID;

   public string Name;

   public bool isCollected = false;
   public PlayerMovement target;
   public bool isWeapon;

   private void Awake()
    {
        if (target == null)
            target = FindAnyObjectByType<PlayerMovement>();
    }

   public virtual void PickUp()
    {
        Sprite itemIcon = GetComponent<Image>().sprite; // Get the item's sprite
        if (ItemPopupUIController.Instance != null)
        {
            ItemPopupUIController.Instance.ShowItemPickup(Name, itemIcon); // Show the item pickup popup
        }
        else
        {
            Debug.LogWarning("ItemPopupUIController instance is not set.");
        }
       
    }

    public virtual void Use()
    {
        if (target == null)
            target = FindAnyObjectByType<PlayerMovement>();

        if (isWeapon && target != null)
        {
            target.normalAttackName = Name;
            target.TriggerAttack();
        }

        Debug.Log($"Using item: {Name}");
    }

}
