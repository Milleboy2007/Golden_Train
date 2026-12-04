using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Panels")]
    public GameObject menuPanel;
    public GameObject instructionPanel;
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject winPanel;

    private int aliveEnemies = 0;
    private bool firstLocomotiveArrived = false;
    private bool hasWon = false;
    [SerializeField]
    private Button button;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void Start()
    {
        aliveEnemies = 0;
        firstLocomotiveArrived = false;
        hasWon = false;

        CursorSwitch(true);

        if (menuPanel != null) menuPanel.SetActive(true);
        if (instructionPanel != null) instructionPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
        if (button != null) button.interactable = false;

        Time.timeScale = 0f;
    }

    public void CursorSwitch(bool showCursor)
    {
        if (showCursor)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        } else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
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
        CursorSwitch(true);
        if (hasWon) return;
        hasWon = true;

        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void StartGame()
    {
        CursorSwitch(false);
        if (menuPanel != null) menuPanel.SetActive(false);
        if (button != null) button.gameObject.SetActive(true);
        Time.timeScale = 1f;    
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
        Time.timeScale = 1f; // remet le jeu normal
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