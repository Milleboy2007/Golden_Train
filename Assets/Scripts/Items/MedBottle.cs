using TMPro;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class MedBottle : MonoBehaviour
{
    [SerializeField] private int valeur = 1;

    [SerializeField] private TMP_Text interactMedBottle;
    private bool joueurProche = false;

    private void Awake()
    {
        if (interactMedBottle != null)
        {
            interactMedBottle.GameObject().SetActive(false);
        }
    }

    private void Update()
    {
        if (joueurProche && Input.GetKeyDown("f"))
        {
            if (InventoryManager.Instance == null)
            {
                Debug.LogError("InventoryManager isn't present.");
                return;
            }

            InventoryManager.Instance.AddHealthBottle(valeur);
            interactMedBottle.GameObject().SetActive(false);
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider autre)
    {
        if (!autre.CompareTag("Player"))
            return;

        if (autre.CompareTag("Player"))
        {
            joueurProche = true;
            interactMedBottle.GameObject().SetActive(true);

        }
    }

    private void OnTriggerExit(Collider autre)
    {
        if (autre.CompareTag("Player"))
        {
            interactMedBottle.GameObject().SetActive(false);
            joueurProche = false;
        }
    }
}
