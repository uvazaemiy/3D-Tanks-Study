using UnityEngine;

public class DamageableTarget : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100;

    private float currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
            Destroy(gameObject);
    }
}