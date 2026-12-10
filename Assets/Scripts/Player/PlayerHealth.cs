using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)]
    private int maxHealth = 100;
    private int currentHealth;

    [SerializeField]
    private Image healthBar;

    [Header("Mort Instantanée")]
    [SerializeField] private string tagMortInstantanee = "";
    [SerializeField] private LayerMask layerMortInstantanee;

    private AnimationPlayer animationPlayer;
    private PlayerDamageEffect PlayerDamageScript;

    public bool IsDead => currentHealth <= 0;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateSlider();
        PlayerDamageScript = GetComponent<PlayerDamageEffect>();
        animationPlayer = GetComponent<AnimationPlayer>();
    }

    public void TakeDamage(int damageValue)
    {
        if (currentHealth <= 0) return;

        currentHealth -= damageValue;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            UpdateSlider();
            Die();
        }
        else
        {
            Debug.Log("Aïe ! Le joueur perd " + damageValue + " PV. Reste : " + currentHealth);

            if (animationPlayer != null) animationPlayer.JouerDegats();
            if (PlayerDamageScript != null) PlayerDamageScript.DeclencherEffet();

            UpdateSlider();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        VerifierContactMortel(collision.gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        VerifierContactMortel(other.gameObject);
    }

    private void VerifierContactMortel(GameObject objet)
    {
        if (IsDead) return;

        bool bonTag = !string.IsNullOrEmpty(tagMortInstantanee) && objet.CompareTag(tagMortInstantanee);
        bool bonLayer = (layerMortInstantanee.value & (1 << objet.layer)) != 0;

        if (bonTag || bonLayer)
        {
            TakeDamage(currentHealth);
        }
    }

    void Die()
    {
        PlayerController controller = GetComponent<PlayerController>();
        if (controller != null) controller.enabled = false;

        PlayerAttack attack = GetComponent<PlayerAttack>();
        if (attack != null) attack.enabled = false;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            rb.angularVelocity = Vector3.zero;
            rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
        }

        if (animationPlayer != null) animationPlayer.JouerMort();
        Invoke(nameof(CallGameOver), 2.5f);
    }

    void CallGameOver()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        FindAnyObjectByType<GameManager>().GameOver();
    }

    void UpdateSlider()
    {
        if (healthBar != null)
        {
            healthBar.fillAmount = (float)currentHealth / maxHealth;
        }
    }

    public bool GetStateHealth()
    {
        return currentHealth < maxHealth && currentHealth > 0;
    }

    public void AddHealth(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
        UpdateSlider();
    }
}