using UnityEngine;

public class AmoScript : MonoBehaviour
{
    [Header("Reglage")]
    [SerializeField] private float speed = 25f;
    [SerializeField] private float tempsDeVie = 3f;

    private Rigidbody rb;
    private int degats;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }

    void Start()
    {
        Destroy(gameObject, tempsDeVie);
    }

    public void ConfigurerDegats(int montantDegats, Vector3 direction)
    {
        degats = montantDegats;
        rb.linearVelocity = direction.normalized * speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player") || other.isTrigger) return;

        if (other.CompareTag("Enemy"))
        {
            Debug.Log($"Ennemi touche: {other.name} pour {degats} degats");

            //TODO: Enlever la vie a l'ennemi

            Destroy(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
