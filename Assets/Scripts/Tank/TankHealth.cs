using UnityEngine;
using System;

public class TankHealth : DamageableTarget
{
    [SerializeField] private float resist = 30;      //% блокувавння
    [SerializeField] private float ScoreMultiplier = 1;

    private void Start()
    {
        Score *= ScoreMultiplier;
    }

    public override void TakeDamage(float damage)
    {
        currentHealth -= CalcResist(damage);
        
        base.TakeDamage(damage);
    }

    private float CalcResist(float damage)
    {
        return damage - (damage * resist / 100);
    }
}