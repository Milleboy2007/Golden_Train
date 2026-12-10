using TMPro;
using UnityEngine;

public class InteractPromptUI : MonoBehaviour
{
    public static InteractPromptUI Instance { get; private set; }

    private TMP_Text promptText;

    private void Awake()
    {
        Instance = this;
        promptText = GetComponent<TMP_Text>();
        gameObject.SetActive(false); // Cache le texte au démarrage
    }

    public void Show(string message)
    {
        if (promptText != null)
            promptText.text = message;

        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}