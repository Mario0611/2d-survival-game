using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class quit : MonoBehaviour
{
    public Button QuitButton;

    void Start()
    {
        QuitButton.onClick.AddListener(QuitGame);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game is afgesloten");
    }
}
