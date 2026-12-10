using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class EnnemiHealth : MonoBehaviour
{
    [Header("Vie")]
    [SerializeField, Min(1)] private int maxHealth = 100;
    [SerializeField] private GameObject backgroundLife;
    [SerializeField] private Image fillLife;
    [SerializeField] private float delaiDisparition = 10f;

    [Header("Régénération")]
    [SerializeField, Min(0f)] private float delayBeforeRegen = 3f;
    [SerializeField, Min(0)] private int pvPerSec = 5;

    private int currentHealth;
    private float timeLastDamage;
    private float regenTimer;
    private bool isDead;

    private EnnemiController ennemiController;
    private AnimationEnnemi animationEnnemi;
    private NavMeshAgent agent;
    private Collider ennemiCollider;
    private Transform cameraTransform;

    private void Awake()
    {
        ennemiController = GetComponent<EnnemiController>();
        animationEnnemi = GetComponent<AnimationEnnemi>();
        agent = GetComponent<NavMeshAgent>();
        ennemiCollider = GetComponent<Collider>();

        if (Camera.main != null) cameraTransform = Camera.main.transform;
    }

    private void Start()
    {
        if (ennemiController != null && ennemiController.Data != null) maxHealth = ennemiController.Data.vieMax;

        currentHealth = maxHealth;

        if (backgroundLife != null) backgroundLife.SetActive(false);

        GameManager.Instance?.RegisterEnemy();
    }

    private void Update()
    {
        if (isDead || currentHealth >= maxHealth || pvPerSec <= 0) return;

        if (Time.time >= timeLastDamage + delayBeforeRegen)
        {
            regenTimer += Time.deltaTime;
            float timeForOnePv = 1f / pvPerSec;

            if (regenTimer >= timeForOnePv)
            {
                currentHealth = Mathf.Min(currentHealth + 1, maxHealth);
                regenTimer = 0f;
                UpdateSlider();
            }
        }
    }

    private void LateUpdate()
    {
        if (backgroundLife != null && backgroundLife.activeSelf && cameraTransform != null)
        {
            backgroundLife.transform.forward = cameraTransform.forward;
        }
    }

    public void TakeDamage(int degatAmount)
    {
        if (isDead) return;

        currentHealth -= degatAmount;
        timeLastDamage = Time.time;
        regenTimer = 0f;

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
        else
        {
            animationEnnemi?.JouerDegats();
        }

        UpdateSlider();
    }

    private void Die()
    {
        isDead = true;
        GameManager.Instance?.UnregisterEnemy();
        animationEnnemi?.JouerMort();

        if (backgroundLife != null) backgroundLife.SetActive(false);

        if (agent != null)
        {
            if (agent.isOnNavMesh)
            {
                agent.isStopped = true;
                agent.ResetPath();
            }
            agent.enabled = false;
        }

        if (ennemiController != null) ennemiController.enabled = false;
        if (animationEnnemi != null) animationEnnemi.enabled = false;
        if (ennemiCollider != null) ennemiCollider.enabled = false;

        Destroy(gameObject, delaiDisparition);
    }

    private void UpdateSlider()
    {
        if (fillLife != null) fillLife.fillAmount = (float)currentHealth / maxHealth;

        if (backgroundLife != null) backgroundLife.SetActive(currentHealth < maxHealth && currentHealth > 0);
    }
}