using UnityEngine;

public class Echelle : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) other.GetComponent<PlayerController>()?.DefinirSurEchelle(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) other.GetComponent<PlayerController>()?.DefinirSurEchelle(false);
    }
}
