using UnityEngine;

public class TankHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100;
    [SerializeField] private float resist = 30;      //% блокувавння
    [Space]
    [SerializeField] private float currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= CalcResist(damage);
        
        if (currentHealth <= 0)
            Destroy(gameObject);
    }

    private float CalcResist(float damage)
    {
        return damage - (damage * resist / 100);
    }
}