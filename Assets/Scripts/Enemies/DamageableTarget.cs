using UnityEngine;
using System;

public class DamageableTarget : MonoBehaviour, IDamageable
{
    [Header("Health")]
    [SerializeField] private float maxHealth = 100;
    [Space]
    [SerializeField] protected float currentHealth;
    [Header("Score")]
    [SerializeField] protected float Score = 100;

    public static event Action<float> OnDeath;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public virtual void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            OnDeath?.Invoke(Score);
            Destroy(gameObject);
        }
    }
}