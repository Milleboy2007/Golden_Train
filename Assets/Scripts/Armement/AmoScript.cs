using UnityEngine;

public class AmoScript : MonoBehaviour
{
    [Header("Reglage")]
    [SerializeField] private float speed = 25f;
    [SerializeField] private float tempsDeVie = 3f;

    private Rigidbody rb;
    private int degats;
    private string tagTireur = "Player";

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }

    void Start()
    {
        Destroy(gameObject, tempsDeVie);
    }

    public void ConfigurerDegats(int montantDegats, Vector3 direction, string tagProprio = "Player")
    {
        degats = montantDegats;
        tagTireur = tagProprio;
        rb.linearVelocity = direction.normalized * speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag(tagTireur) || other.transform.root.CompareTag(tagTireur) || other.isTrigger) return;

        if (tagTireur == "Player" && other.CompareTag("Enemy"))
        {
            Debug.Log($"Ennemi touche: {other.name} pour {degats} degats");

            other.GetComponent<EnnemiHealth>()?.TakeDamage(degats);

        }
        else if (tagTireur == "Enemy" && other.CompareTag("Player"))
        {
            other.GetComponent<PlayerHealth>()?.TakeDamage(degats);
        }
        
        Destroy(gameObject);
    }
}
