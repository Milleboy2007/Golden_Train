using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Configuration Scène")]
    [SerializeField] private string nomSceneMenu = "NomSceneMenu";

    [Header("HUD")]
    [SerializeField] private TMP_Text texteCompteurEnnemis;
    [SerializeField] private Button button;

    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject winPanel;

    private int aliveEnemies = 0;
    private int totalEnemies = 0;
    private bool firstLocomotiveArrived = false;
    private bool hasWon = false;

    public int AliveEnemies => aliveEnemies;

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

        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);

        if (button != null)
        {
            button.gameObject.SetActive(true);
            button.interactable = true;
        }

        MettreAJourCompteurEnnemis();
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
        totalEnemies++;
        MettreAJourCompteurEnnemis();
    }

    public void UnregisterEnemy()
    {
        aliveEnemies = Mathf.Max(0, aliveEnemies - 1);
        MettreAJourCompteurEnnemis();
        CheckWinCondition();
    }

    private void MettreAJourCompteurEnnemis()
    {
        if (texteCompteurEnnemis != null)
        {
            texteCompteurEnnemis.text = $"Ennemis restant: {aliveEnemies} / {totalEnemies}";
        }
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

    public void GameOver()
    {
        CursorSwitch(true);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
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

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMenu()
    {
        Time.timeScale = 1f;
        CursorSwitch(true);

        if (!string.IsNullOrEmpty(nomSceneMenu))
        {
            SceneManager.LoadScene(nomSceneMenu);
        }
        else
        {
            SceneManager.LoadScene(0);
        }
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