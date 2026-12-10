using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Panels")]
    public GameObject instructionPanel;
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject winPanel;

    [SerializeField] private Button button;

    private int aliveEnemies = 0;
    private bool firstLocomotiveArrived = false;
    private bool hasWon = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        firstLocomotiveArrived = false;
        hasWon = false;

        if (instructionPanel != null) instructionPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);

        if (button != null)
        {
            button.gameObject.SetActive(true);
            button.interactable = true;
        }

        CursorSwitch(false);
        Time.timeScale = 1f;
    }

    public void CursorSwitch(bool showCursor)
    {
        Cursor.lockState = showCursor ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = showCursor;
    }

    public void RegisterEnemy()
    {
        aliveEnemies++;
    }

    public void UnregisterEnemy()
    {
        aliveEnemies = Mathf.Max(0, aliveEnemies - 1);
        CheckWinCondition();
    }

    public void OnFirstLocomotiveArrived()
    {
        firstLocomotiveArrived = true;
        CheckWinCondition();
    }

    private void CheckWinCondition()
    {
        if (!hasWon && firstLocomotiveArrived && aliveEnemies <= 0)
        {
            WinGame();
        }
    }

    public void WinGame()
    {
        if (hasWon) return;
        hasWon = true;

        CursorSwitch(true);
        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void OpenInstructions()
    {
        if (instructionPanel != null) instructionPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void CloseInstructions()
    {
        if (instructionPanel != null) instructionPanel.SetActive(false);
        Time.timeScale = 0f;
    }

    public void GameOver()
    {
        CursorSwitch(true);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Pause()
    {
        CursorSwitch(true);
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        CursorSwitch(false);
        Time.timeScale = 1f;
    }

    public void Quit()
    {
        Time.timeScale = 1f;
        Application.Quit();

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}