
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Timer")]
    [SerializeField] private TMP_Text timerText;

    [Header("Victory Screen")]
    [SerializeField] private GameObject victoryScreen;

    private float elapsedTime = 0f;
    private bool gameEnded = false;
    private bool timerStarted = false;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        elapsedTime = 0f;
        gameEnded = false;
        timerStarted = false;

        victoryScreen.SetActive(false);

        UpdateTimerDisplay();
    }

    private void Update()
    {
        if (gameEnded)
            return;

        playercontroller player = FindFirstObjectByType<playercontroller>();

        if (player != null && !timerStarted)
        {
            if (player.HasMoved())
                timerStarted = true;
        }

        if (timerStarted)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerDisplay();
        }
    }

    private void UpdateTimerDisplay()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);
        int milliseconds = Mathf.FloorToInt((elapsedTime * 100f) % 100f);

        timerText.text =
            minutes.ToString("00") + ":" +
            seconds.ToString("00") + "." +
            milliseconds.ToString("00");
    }

    public void Win()
    {
        if (gameEnded)
            return;

        gameEnded = true;
        victoryScreen.SetActive(true);

        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResetPlayer()
    {
        Time.timeScale = 1f;

        playercontroller player = FindFirstObjectByType<playercontroller>();

        if (player != null)
        {
            player.ResetToStart();
        }

        elapsedTime = 0f;
        timerStarted = false;
        gameEnded = false;

        victoryScreen.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        UpdateTimerDisplay();
    }


    public void ExitGame()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Application.Quit();
    }
}

