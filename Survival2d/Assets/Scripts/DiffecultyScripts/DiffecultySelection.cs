using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DifficultySelection : MonoBehaviour
{
    public Button EasyButton;
    public Button NormalButton;
    public Button HardButton;

    const string KEY = "spawnInterval";

    void Start()
    {
        EasyButton.onClick.AddListener(SetEasy);
        NormalButton.onClick.AddListener(SetNormal);
        HardButton.onClick.AddListener(SetHard);
    }

    void SetEasy()
    {
        PlayerPrefs.SetFloat(KEY, 7f);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Game"); // vervang "Game" door je echte game scene naam
    }

    void SetNormal()
    {
        PlayerPrefs.SetFloat(KEY, 5f);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Game");
    }

    void SetHard()
    {
        PlayerPrefs.SetFloat(KEY, 3f);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Game");
    }
}
