using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
{
    private Rigidbody projectileRigidbody;
    private float damage;
    private float lifetime;
    private Collider[] ownerColliders;
    private bool isInitialized;

    private void Awake()
    {
        projectileRigidbody = GetComponent<Rigidbody>();
    }

    public void Initialize(
        float newDamage, 
        float speed, 
        float newLifetime,
        Collider[] newOwnerCollider
        )
    {
        damage = newDamage;
        lifetime = newLifetime;
        ownerColliders = newOwnerCollider;
        
        isInitialized = true;

        if (ownerColliders[0] != null &&
            TryGetComponent(out Collider projectileCollider))
        {
            foreach (Collider col in ownerColliders)
               Physics.IgnoreCollision(projectileCollider, col);
        }

        projectileRigidbody.linearVelocity =
            transform.forward * speed;

        Destroy(gameObject, lifetime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isInitialized)
            return;

        try
        {
            IDamageable target = collision.collider.GetComponentInParent<IDamageable>();
            target.TakeDamage(damage);
        }
        catch (Exception e)
        {
            /*Console.WriteLine(e);
            throw;*/
        }

        Destroy(gameObject);
    }
}