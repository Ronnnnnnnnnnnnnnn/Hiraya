// AI-assisted (Claude), 2026-12-01. Tingnan ang AI-ASSIST.md
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] GameObject settingsScreen;
    [SerializeField] GameObject controls;
    [SerializeField] GameObject pauseButton;
    [SerializeField] Player player;
    [SerializeField] string menuScene = "Mainmenu";

    public void Pause()
    {
        player.Move(Vector3.zero);
        controls.SetActive(false);
        pauseButton.SetActive(false);
        panel.SetActive(true);
        Time.timeScale = 0f;   // tigil ang galaw
    }

    public void Resume()
    {
        panel.SetActive(false);
        controls.SetActive(true);
        pauseButton.SetActive(true);
        Time.timeScale = 1f;
    }

    public void OpenSettings()
    {
        panel.SetActive(false);
        settingsScreen.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsScreen.SetActive(false);
        panel.SetActive(true);
    }

    public void ToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuScene);
    }
}
