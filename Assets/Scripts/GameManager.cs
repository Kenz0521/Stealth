using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject victoryPanel;

    private bool gameEnded = false;

    void Start()
    {
        Time.timeScale = 1f;

        // Hide the victory screen at the start.
        victoryPanel.SetActive(false);
    }

    public void WinGame()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        Debug.Log("Mission Complete!");

        // Display the victory screen.
        victoryPanel.SetActive(true);

        // Pause the game.
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartGame()
    {
        // Resume time before restarting.
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;

        Application.Quit();

        Debug.Log("Game Quit.");
    }
}
