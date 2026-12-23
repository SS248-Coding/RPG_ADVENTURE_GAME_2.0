using UnityEngine;
using UnityEngine.EventSystems;

public class ItemDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{

     // Start is called once before the first execution of Update after the MonoBehaviour is created
    Transform originalParent; // Store the original parent of the item
    CanvasGroup canvasGroup; // Reference to the CanvasGroup component for controlling interactivity
    public float itemScale = GameGlobals.globalScale; // Scale factor for the item when dragging
    public float minDropDistance = 2f; // Minimum distance from the inventory panel to allow dropping the item outside
    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>(); // Get the CanvasGroup component attached to the item
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        transform.SetParent(transform.root); // Move the item to the root of the canvas to ensure it appears on top of other UI elements
        canvasGroup.blocksRaycasts = false; // Disable raycast blocking so that the item can be dragged over other UI elements
        canvasGroup.alpha = 0.6f; // Make the item semi-transparent to indicate that it is being dragged
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position; // Update the position of the item to follow the mouse cursor
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true; // Re-enable raycast blocking so that the item can interact with other UI elements
        canvasGroup.alpha = 1f; // Restore the item's opacity to fully visible
        Slot dropSlot = eventData.pointerEnter?.GetComponent<Slot>(); // Check if the item was dropped over a slot
        
        if (dropSlot == null)
        {
            GameObject item = eventData.pointerEnter;
            if (item != null)
            {
                dropSlot = item.GetComponentInParent<Slot>(); // If the item was dropped over another item, get the slot of that item
            }
        }

        Slot originalSlot = originalParent.GetComponent<Slot>(); // Get the original slot of the item
        if (dropSlot != null)
        {
            if (dropSlot.currentItem != null)
            {
                dropSlot.currentItem.transform.SetParent(originalSlot.transform);  // Move the existing item in the target slot back to the original slot
                originalSlot.currentItem = dropSlot.currentItem; // Update the original slot's current item reference
                dropSlot.currentItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Center the existing item in the original slot
               
            } else 
            {
                originalSlot.currentItem = null; // Clear the original slot's current item reference if the target slot is empty
            }
            transform.SetParent(dropSlot.transform); // Move the dragged item to the target slot
            dropSlot.currentItem = gameObject; // Update the target slot's current item reference to the
        } else {

            if (!IsWithinInventoryBounds(eventData.position))
            {
                DropItem(originalSlot);
            } else
            {
                transform.SetParent(originalParent); // Move the dragged item back to its original parent if it was not dropped over a valid slot
            }

            
        }

        GetComponent<RectTransform>().anchoredPosition = Vector2.zero; // Center the dragged item in its new parent (either the target slot or the original parent)
    }

    bool IsWithinInventoryBounds(Vector2 position)
    {
        
        RectTransform inventoryRect = originalParent.GetComponentInParent<RectTransform>(); // Get the RectTransform of the inventory panel
        return RectTransformUtility.RectangleContainsScreenPoint(inventoryRect, position); // Check if the position is within the bounds of the inventory panel
    }

    void DropItem(Slot originalSlot)
    {
        originalSlot.currentItem = null;
        Transform player = GameObject.FindGameObjectWithTag("Player")?.transform; // Find the player object in the scene
        if (player == null)
        {
            Debug.LogError("Player object not found in the scene."); // Log an error if the player object is not found
            return;
        }

        Vector2 dropOffset = Random.insideUnitCircle.normalized * minDropDistance; // Generate a random offset for dropping the item
        Vector2 dropPosition = (Vector2)player.position + dropOffset; // Calculate the drop position based on the player's position and the random offset

        
        gameObject.GetComponent<RectTransform>().localScale = GameGlobals.globalScale * Vector3.one; // Scale down the item to half its original size when dropping
        GameObject item = Instantiate(gameObject, dropPosition, Quaternion.identity); // Instantiate the item at the calculated drop position
        item.GetComponent<BounceEffect>().StartBounce(); // Start the bounce effect on the dropped item
        Item droppedItem = item.GetComponent<Item>();
        if (droppedItem != null)
        {
            droppedItem.isCollected = false;
        }
        Destroy(gameObject); // Destroy the original item object in the inventory
    }

    

   
}
