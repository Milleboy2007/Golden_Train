using UnityEngine;

public class Ammobox : MonoBehaviour
{
    [SerializeField] private int valeur = 1;
    [SerializeField] private string texteInteraction = "Appuyez sur [E] pour ramasser les munitions";

    private bool joueurProche = false;

    private void Update()
    {
        if (joueurProche && Input.GetKeyDown(KeyCode.E))
        {
            if (InventoryManager.Instance == null)
            {
                Debug.LogError("InventoryManager isn't present.");
                return;
            }

            InventoryManager.Instance.AddAmmo(valeur);

            if (InteractPromptUI.Instance != null)
                InteractPromptUI.Instance.Hide();

            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider autre)
    {
        if (!autre.CompareTag("Player"))
            return;

        joueurProche = true;

        if (InteractPromptUI.Instance != null)
            InteractPromptUI.Instance.Show(texteInteraction);
    }

    private void OnTriggerExit(Collider autre)
    {
        if (!autre.CompareTag("Player"))
            return;

        joueurProche = false;

        if (InteractPromptUI.Instance != null)
            InteractPromptUI.Instance.Hide();
    }
}
