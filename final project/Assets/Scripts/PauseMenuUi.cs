
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenuUI : MonoBehaviour
{
    [Header("Pause Menu")]
    public GameObject pauseMenuScreen;

    [Header("Save System")]
    public SaveSystem saveSystem;

    void Start()
    {
        pauseMenuScreen.SetActive(false);
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (pauseMenuScreen.activeSelf)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        pauseMenuScreen.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        pauseMenuScreen.SetActive(false);
        Time.timeScale = 1f;
    }

    public void SaveGame()
    {
        if (saveSystem != null)
            saveSystem.SaveGame();
    }

    public void LoadGame()
    {
        if (saveSystem != null)
            saveSystem.LoadGame();
    }

    public void ExitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
        Debug.Log("Game exited.");
    }
}
