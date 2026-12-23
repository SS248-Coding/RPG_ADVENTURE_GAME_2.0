using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SourceItem : MonoBehaviour, IDamageable
{
    
    public bool isOpened { get; private set; }
    public string sourceID { get; private set; }
    public List<GameObject> itemPrefabs; // Reference to the item prefab to be spawned when the chest is opened
    public Sprite openedSprite; // Sprite to display when the chest is opened

    public string itemRequiredToBreak;

    public float maxHealth = 100f;
    public float health = 100f;
    public bool isBeingMined = false;
    public PlayerMovement target;

    [SerializeField] private Color flashColor = new Color(1f, 0.4f, 0.4f, 1f); // Light red/warm flash
    [SerializeField] private float flashDuration = 0.1f;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Coroutine flashRoutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        if (target == null)
            target = FindAnyObjectByType<PlayerMovement>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    void Start()
    {
        sourceID ??= GlobalHelper.GenerateUniqueID(gameObject); // Generate a unique ID for the chest based on its position and scene

    }

    // Update is called once per frame
    void Update()
    {
        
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
        
        if (opened) {
            Destroy(gameObject);
        }
    }

    public void TakeDamage(float amount, Vector2 knockbackDir = default, float knockbackForce = 0)
    {   
        if (itemRequiredToBreak == target.normalAttackName)
        {
            health -= amount;
            if (health <= 0) {
                OpenChest();
                SetOpened(true);
            } 

            if (spriteRenderer != null)
            {
                if (flashRoutine != null)
                    StopCoroutine(flashRoutine);

                flashRoutine = StartCoroutine(FlashRoutine());
            }
        }


       
    }

    private IEnumerator FlashRoutine()
    {
        spriteRenderer.color = flashColor;

        float elapsed = 0f;
        while (elapsed < flashDuration)
        {
            if (!PauseController.isGamePaused)
                elapsed += Time.deltaTime;
            yield return null;
        }

        spriteRenderer.color = originalColor;
        flashRoutine = null;
    }
}
