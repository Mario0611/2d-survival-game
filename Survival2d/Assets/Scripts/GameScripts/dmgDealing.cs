using UnityEngine;
using System.Collections;

public class dmgDealing : MonoBehaviour
{
    [SerializeField] private float damage = 25f; 
    [SerializeField] private GameObject owner; // wie dit object "bezit"

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject == owner) return;

        if (other.CompareTag("Enemy"))
        {
            UnitHP enemy = other.GetComponentInParent<UnitHP>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }

        if (other.CompareTag("Player"))
        {
            UnitHP player = other.GetComponent<UnitHP>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }
        }
    }

    public void SetOwner(GameObject newOwner)
    {
        owner = newOwner;
    }

    // ✅ Damage boost functies
    public void StartDamageBoost(float boostAmount, float duration)
    {
        StartCoroutine(DamageBoostCoroutine(boostAmount, duration));
    }

    private IEnumerator DamageBoostCoroutine(float boostAmount, float duration)
    {
        damage *= boostAmount;
        yield return new WaitForSeconds(duration);
        damage /= boostAmount;
    }
}
