using UnityEngine;
using UnityEngine.UI;

public class UnitHP : MonoBehaviour
{
    [Header("Health instellingen")]
    [SerializeField] private float maxHP = 100;
    [SerializeField] private float currentHP = 100;

    [Header("UI")]
    [SerializeField] private Slider slider;

    private void Awake()
    {
        currentHP = maxHP;
        // Zorg dat slider meteen klopt bij het starten
        if (slider != null)
        {
            slider.maxValue = maxHP;
            slider.value = currentHP;
        }
    }

    private void Update()
    {
        UpdateHealthBar();
    }

    /// <summary>
    /// Roep deze aan om schade toe te brengen.
    /// </summary>
    public void TakeDamage(float amount)
    {
        currentHP = Mathf.Clamp(currentHP - amount, 0f, maxHP);
        UpdateHealthBar();

        if (currentHP <= 0f)
        {
            Die();
        }
    }

    private void Die()
{
    if (gameObject.CompareTag("Player"))
    {
        // Laat DeadScreen zien i.p.v. direct destroyen
        DeadScreen deadScreen = FindObjectOfType<DeadScreen>();
        if (deadScreen != null)
        {
            deadScreen.ShowDeadScreen();
        }

        // Je kan de player "uitschakelen" ipv destroyen
        gameObject.SetActive(false);
    }
    else
    {
        // Check of er een DropChance component aanwezig is
        DropChance drop = GetComponent<DropChance>();
        if (drop != null)
        {
            drop.TryDrop(); // kans om een power-up te droppen
        }

        // Enemy verwijderen
        Destroy(gameObject);
    }
}


    public void Heal(float amount)
    {
        currentHP = Mathf.Clamp(currentHP + amount, 0f, maxHP);
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
    if (slider != null)
        {
            slider.maxValue = maxHP;
            slider.value = currentHP;
        }
    }
}
