using UnityEngine;
using UnityEngine.UI;

public class DeadScreen : MonoBehaviour
{
    [Header("UI Elementen")]
    public GameObject deadScreenUI;  // je panel
    public Text highscoreText;       // Text voor highscore
    public DeathTimer deathTimer;    // je DeathTimer component

    private bool isDead = false;

    void Start()
    {
        if (deadScreenUI != null)
            deadScreenUI.SetActive(false);

        if (highscoreText != null)
            highscoreText.text = "";

        // zorg dat timer text zichtbaar is bij start
        if (deathTimer != null && deathTimer.timerText != null)
            deathTimer.timerText.gameObject.SetActive(true);

        Time.timeScale = 1f;
    }

    void Update()
    {
        if (!isDead)
        {
            // check of de speler nog bestaat
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                ShowDeadScreen();
            }
        }
    }

    public void ShowDeadScreen()
    {
        if (isDead) return;
        isDead = true;

        // Stop de DeathTimer
        if (deathTimer != null)
        {
            deathTimer.StopTimer();

            // deactiveer de gameplay-timer Text
            if (deathTimer.timerText != null)
                deathTimer.timerText.gameObject.SetActive(false);
        }

        // toon het DeadScreen panel
        if (deadScreenUI != null)
            deadScreenUI.SetActive(true);

        // toon de highscore
        if (highscoreText != null && deathTimer != null)
            highscoreText.text = "Highscore: " + Mathf.RoundToInt(deathTimer.timer).ToString() + "s";

        Time.timeScale = 0f;
    }

    // Voeg in je "Restart Level" of "Play Again" button functie toe:
    public void ResetTimerUI()
    {
        if (deathTimer != null && deathTimer.timerText != null)
        {
            deathTimer.timerText.gameObject.SetActive(true);
        }
    }
}
