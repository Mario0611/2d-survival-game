using UnityEngine;

public class DropChance : MonoBehaviour
{
    [SerializeField] private GameObject[] powerUpPrefabs; // array van power-ups
    [SerializeField] private float dropChance = 0.2f;     // kans om überhaupt iets te droppen

    public void TryDrop()
    {
        float roll = Random.value;
        if (roll <= dropChance && powerUpPrefabs.Length > 0)
        {
            // kies een willekeurige power-up uit de array
            int index = Random.Range(0, powerUpPrefabs.Length);
            Instantiate(powerUpPrefabs[index], transform.position, Quaternion.identity);
        }
    }
}
