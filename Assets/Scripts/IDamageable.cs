using UnityEngine;

public interface IDamageable
{
    void TakeDamage(float amount, Vector2 knockbackDir = default, float knockbackForce = 0f);
}