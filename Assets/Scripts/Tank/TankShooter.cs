using UnityEngine;

public class TankShooter : MonoBehaviour
{
    [Header("Feedback")]
    [SerializeField] protected ParticleSystem[] muzzleFlashes;
    [SerializeField] protected AudioSource audioSource;
    [SerializeField] protected AudioClip shootClip;
    
    [Header("Settings")]
    [SerializeField] protected TankConfig config;
    [SerializeField] protected Transform[] firePoint;
    [SerializeField] protected Collider[] ownerColliders;
    [SerializeField] private bool isPlayer = false;

    protected float nextFireTime;

    private void Update()
    {
        if (isPlayer && Input.GetMouseButtonDown(0))
            TryShoot();
    }

    public virtual void TryShoot()
    {
        if (config == null || config.projectilePrefab == null || firePoint == null)
            return;

        if (Time.time < nextFireTime)
            return;

        Projectile projectile = Instantiate(config.projectilePrefab, firePoint[0].position, firePoint[0].rotation);

        projectile.Initialize(
            config.damage,
            config.projectileSpeed,
            config.projectileLifetime,
            ownerColliders
        );

        if (muzzleFlashes[0] != null)
            foreach (ParticleSystem ps in muzzleFlashes)
                ps.Play();

        if (audioSource != null && shootClip != null)
            audioSource.PlayOneShot(shootClip);
        
        nextFireTime = Time.time + config.fireCooldown;
    }
}