using UnityEngine;
using UnityEngine.UI;

public class DeathTimer : MonoBehaviour
{
    public UnitHP playerHP; // Sleep hier je speler UnitHP-component in
    public Text timerText;  // Sleep hier een UI Text in om de timer te tonen

    public float timer = 0f;
    private bool isRunning = true;
    

    void Update()
    {
        if (isRunning)
        {
            timer += Time.deltaTime;
            timerText.text = Mathf.RoundToInt(timer).ToString() + "s";
        }
    }

    // Roep dit aan wanneer de speler sterft
    public void StopTimer()
    {
        isRunning = false;
    }
}
