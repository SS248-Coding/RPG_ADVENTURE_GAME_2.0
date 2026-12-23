using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour, IDamageable
{
    public GameObject target;
    public GameObject rangeObj;

    public float maxHealth = 100f;
    public float health = 100f;

    [SerializeField] private float knockbackDuration = 0.15f;
    private Vector2 knockbackVelocity;
    private float knockbackTimer;

    private CircleCollider2D range;
    private Animator animator;

    private bool inside = false;
    public float speed = 3f;
    public Vector3 origin;

    public Image fillBar;

    private bool isDead = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        origin = transform.position;
        if (rangeObj != null)
            range = rangeObj.GetComponent<CircleCollider2D>();
    }

    void Update()
    {
        if (fillBar != null)
            fillBar.fillAmount = health / maxHealth;

        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.deltaTime;
            transform.position += (Vector3)(knockbackVelocity * Time.deltaTime);
            animator.SetBool("isWalking", false);
            return;
        }

        Vector3 destination = inside && target != null ? target.transform.position : origin;
        MoveTowardPoint(destination);
    }

    public bool IsRangeCollider(Collider2D col)
    {
        return range != null && col == range;
    }

    public void TakeDamage(float amount, Vector2 knockbackDir = default, float knockbackForce = 0f)
    {
        if (isDead) return;

        health = Mathf.Clamp(health - amount, 0f, maxHealth);
        Debug.Log($"[Enemy] '{name}' took {amount} dmg | remaining health: {health}/{maxHealth}");

        if (fillBar != null)
            fillBar.fillAmount = health / maxHealth;

        if (knockbackForce > 0f && knockbackDir.sqrMagnitude > 0.0001f)
        {
            knockbackVelocity = knockbackDir.normalized * knockbackForce;
            knockbackTimer = knockbackDuration;
        }

        if (health <= 0f) {
            Destroy(gameObject);
        }
    }


    void Die()
    {
        gameObject.SetActive(false);
        transform.position = origin;
        isDead = true;
    }

    void MoveTowardPoint(Vector3 destination)
    {
        Vector2 previousPos = transform.position;
        Vector2 nextPos = Vector2.MoveTowards(previousPos, destination, speed * Time.deltaTime);

        transform.position = new Vector3(nextPos.x, nextPos.y, transform.position.z);

        Vector2 delta = nextPos - previousPos;
        bool isMoving = delta.sqrMagnitude > 0.000001f;

        animator.SetBool("isWalking", isMoving);

        if (isMoving)
        {
            Vector2 direction = delta.normalized;
            animator.SetFloat("InputX", direction.x);
            animator.SetFloat("InputY", direction.y);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("PlayHasEntered");
            inside = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("PlayHasExited");
            inside = false;
        }
    }
}
