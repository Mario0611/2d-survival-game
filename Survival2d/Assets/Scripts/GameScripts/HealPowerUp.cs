using UnityEngine;

public class HealPowerUp : MonoBehaviour
{
    [SerializeField] private float healAmount = 25f; // hoeveel HP de speler krijgt

    private void OnTriggerEnter2D(Collider2D other) // gebruik OnTriggerEnter2D als je 2D doet
    {
        if (other.CompareTag("Player")) // check of de speler het oppakt
        {
            // Pak het UnitHP script van de speler
            UnitHP playerHP = other.GetComponent<UnitHP>();
            if (playerHP != null)
            {
                playerHP.Heal(healAmount); // heal de speler
            }

            // Verwijder de power-up nadat hij is opgepakt
            Destroy(gameObject);
        }
    }
}
