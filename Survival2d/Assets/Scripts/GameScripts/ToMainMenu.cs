using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ToMainMenu : MonoBehaviour
{
    public Button ToMainMenuButton;

    void Start()
    {
        ToMainMenuButton.onClick.AddListener(ToStartUp);
        Time.timeScale = 1f;
    }

    public void ToStartUp()
    {
        SceneManager.LoadScene("StartUp");
    }
}
