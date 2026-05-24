using UnityEngine;
using UnityEngine.SceneManagement;
public class GameSettingUI : MonoBehaviour
{
    public GameObject settingPanel;

    // Membuka panel option
    public void OpenOption()
    {
        settingPanel.SetActive(true);

        // Pause game
        Time.timeScale = 0f;
    }

    // Menutup panel option
    public void CloseOption()
    {
        settingPanel.SetActive(false);

        // Lanjut game
        Time.timeScale = 1f;
    }

    // Restart game
    public void RestartGame()
    {
        Time.timeScale = 1f;

        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }

    // Quit game
    public void QuitGame()
{
    Time.timeScale = 1f;

    SceneManager.LoadScene("Menu");
}

}