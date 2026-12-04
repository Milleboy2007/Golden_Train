using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Ammobox : MonoBehaviour
{
    [SerializeField] private int valeur = 1;

    [SerializeField] private TMP_Text interactAmmoBox;
    private bool joueurProche = false;

    private void Awake()
    {
        if (interactAmmoBox != null)
        {
            interactAmmoBox.GameObject().SetActive(false);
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

            InventoryManager.Instance.AddAmmo(valeur);
            interactAmmoBox.GameObject().SetActive(false);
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
            interactAmmoBox.GameObject().SetActive(true);

        }
    }

    private void OnTriggerExit(Collider autre)
    {
        if (autre.CompareTag("Player"))
        {
            interactAmmoBox.GameObject().SetActive(false);
            joueurProche = false;
        }
    }
}


//private void OnTriggerEnter(Collider autre)
//    {
//        if (!autre.CompareTag("Player"))
//            return;

//        if (InventoryManager.Instance == null)
//        {
//            Debug.LogError("InventoryManager isn't present.");
//            return;
//        }

//        InventoryManager.Instance.AddAmmo(valeur);
//        Destroy(gameObject);
//    }
//}
