using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    public bool isImmune = false;
    public bool deactivateOnDeath = false;

    public float currentHealth;

    public bool IsDead { get { return currentHealth <= 0f; } }

    public event Action<Health> OnDamaged;
    public event Action<Health> OnDeath;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public bool TakeDamage(float amount)
    {
        if (isImmune || IsDead || amount <= 0f) return false;

        currentHealth = Mathf.Max(currentHealth - amount, 0f);
        Debug.Log(name + " took " + amount + " damage. HP: " + currentHealth + "/" + maxHealth);

        if (OnDamaged != null) OnDamaged(this);
        if (IsDead) Die();

        return true;
    }

    private void Die()
    {
        Debug.Log(name + " died.");

        if (OnDeath != null) OnDeath(this);
        if (deactivateOnDeath) gameObject.SetActive(false);
    }
}