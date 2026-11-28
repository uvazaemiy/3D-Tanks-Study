using UnityEngine;

public class RapidTankShooter : TankShooter
{
    private float nextShotTime;
    private int currentGunIndex;
    private bool initialized;

    public override void TryShoot()
    {
        if (config == null || config.projectilePrefab == null || firePoint == null || firePoint.Length == 0)
            return;

        if (!initialized)
        {
            currentGunIndex = 0;      // першою завжди стріляє ліва гармата
            nextShotTime = 0f;         // перший постріл — одразу
            initialized = true;
        }

        if (Time.time < nextShotTime)
            return;

        int gunIndex = currentGunIndex % firePoint.Length;

        Projectile projectile = Instantiate(
            config.projectilePrefab,
            firePoint[gunIndex].position,
            firePoint[gunIndex].rotation
        );

        projectile.Initialize(
            config.damage,
            config.projectileSpeed,
            config.projectileLifetime,
            ownerColliders
        );

        // Спалах лише для тієї гармати, що стріляє
        if (muzzleFlashes != null && gunIndex < muzzleFlashes.Length && muzzleFlashes[gunIndex] != null)
            muzzleFlashes[gunIndex].Play();

        if (audioSource != null && shootClip != null)
            audioSource.PlayOneShot(shootClip);

        // Наступна гармата, і проміжок між пострілами — половина стандартного КД.
        // Отже кожна гармата стріляє зі своїм КД = config.fireCooldown,
        // а різниця між їхніми пострілами = fireCooldown / 2.
        currentGunIndex = (gunIndex + 1) % firePoint.Length;
        nextShotTime = Time.time + config.fireCooldown * 0.5f;
    }
}