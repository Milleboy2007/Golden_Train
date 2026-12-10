using UnityEngine;

public class ZoneLoco : MonoBehaviour
{
    [Header("Alerte optionnelle si des ennemis sont encore en vie")]
    [SerializeField] private GameObject messageEnnemisRestants;
    [SerializeField] private float dureeAffichage = 3f;

    private void Start()
    {
        if (messageEnnemisRestants != null) messageEnnemisRestants.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        GameManager.Instance?.OnFirstLocomotiveArrived();

        if (GameManager.Instance != null && GameManager.Instance.AliveEnemies > 0 && messageEnnemisRestants != null)
        {
            CancelInvoke(nameof(CacherMessage));
            messageEnnemisRestants.SetActive(true);
            Invoke(nameof(CacherMessage), dureeAffichage);
        }
    }

    private void CacherMessage()
    {
        if (messageEnnemisRestants != null) messageEnnemisRestants.SetActive(false);
    }
}