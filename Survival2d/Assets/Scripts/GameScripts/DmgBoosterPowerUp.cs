using UnityEngine;

public class DmgBoosterPowerUp : MonoBehaviour
{
    [SerializeField] private float boostAmount = 1.5f; // 50% extra damage
    [SerializeField] private float duration = 10f;     // 10 seconden

    private void OnTriggerEnter2D(Collider2D other) // gebruik OnTriggerEnter2D voor 2D
    {
        if (other.CompareTag("Player"))
        {
            dmgDealing addExtraDamage = other.GetComponent<dmgDealing>();
            if (addExtraDamage != null)
            {
                addExtraDamage.StartDamageBoost(boostAmount, duration);
            }

            Destroy(gameObject); // power-up opgepakt, verdwijnt
        }
    }
}
