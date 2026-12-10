using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Configuration Scène")]
    [SerializeField] private string nomSceneJeu = "NomSceneJeu";

    [Header("Panels")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject instructionPanel;

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (menuPanel != null) menuPanel.SetActive(true);
        if (instructionPanel != null) instructionPanel.SetActive(false);
    }

    public void StartGame()
    {
        Time.timeScale = 1f;

        if (!string.IsNullOrEmpty(nomSceneJeu))
        {
            SceneManager.LoadScene(nomSceneJeu);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    public void OpenInstructions()
    {
        if (menuPanel != null) menuPanel.SetActive(false);
        if (instructionPanel != null) instructionPanel.SetActive(true);
    }

    public void CloseInstructions()
    {
        if (instructionPanel != null) instructionPanel.SetActive(false);
        if (menuPanel != null) menuPanel.SetActive(true);
    }

    public void Quit()
    {
        Application.Quit();

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}