using System.Collections.Generic;
using UnityEngine;






[RequireComponent(typeof(PolygonCollider2D), typeof(Rigidbody2D))]
public class AttackHitboxPrefab : MonoBehaviour
{
    [Header("Targeting & Damage")]
    [SerializeField] private LayerMask targetLayers; // Select both Enemy and SourceItem in Inspector
    [SerializeField] private float damage = 20f;

    [Header("Knockback")]
    [SerializeField] private bool applyKnockback = true;
    [SerializeField] private float knockbackForce = 6f;

    [Header("Timing (Seconds)")]
    [SerializeField] private float activeDelay = 0.08f;
    [SerializeField] private float activeDuration = 0.2f;
    [SerializeField] private float lifetime = 0.35f;

    private PolygonCollider2D poly;
    private ContactFilter2D filter;
    private readonly List<Collider2D> hitBuffer = new();
    private readonly HashSet<IDamageable> hitTargets = new();
    private float elapsed;

    private void Awake()
    {
        poly = GetComponent<PolygonCollider2D>();
        poly.isTrigger = true;

        Rigidbody2D body = GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;

        filter = new ContactFilter2D
        {
            useLayerMask = true,
            layerMask = targetLayers,
            useTriggers = true
        };
    }

    private void Start()
    {
        Destroy(gameObject, Mathf.Max(0.05f, lifetime));
    }

    private void Update()
    {
        if (PauseController.isGamePaused)
            return;

        elapsed += Time.deltaTime;

        if (elapsed >= activeDelay && elapsed <= activeDelay + activeDuration)
        {
            int count = poly.Overlap(filter, hitBuffer);
            for (int i = 0; i < count; i++)
            {
                Collider2D col = hitBuffer[i];

                // Ignore the enemy's aggro detection circle
                Enemy enemy = col.GetComponentInParent<Enemy>();
                if (enemy != null && enemy.IsRangeCollider(col))
                    continue;

                IDamageable target = col.GetComponentInParent<IDamageable>();
                if (target != null && hitTargets.Add(target))
                {
                    Vector2 pushDir = (Vector2)(col.transform.position - transform.position);
                    if (pushDir.sqrMagnitude <= 0.0001f)
                        pushDir = transform.right;

                    float force = applyKnockback ? knockbackForce : 0f;
                    target.TakeDamage(damage, pushDir, force);
                }
            }
        }
    }
}
