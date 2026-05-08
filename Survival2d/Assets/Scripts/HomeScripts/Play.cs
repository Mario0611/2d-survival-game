using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Play : MonoBehaviour
{
    public Button PlayButton;
    void Start()
    {
        PlayButton.onClick.AddListener(GoToDiffecultyScene);
    }
    public void GoToDiffecultyScene()
    {
        SceneManager.LoadScene("Diffeculty"); // Vervang "Difficulty" door de exacte naam van je scene
    }
}
