using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnnemiController : MonoBehaviour
{
    private enum Etat { Patrouille, Poursuite, Attaque }

    [Header("Données (ScriptableObject)")]
    [SerializeField] private EnnemiData data;

    [Header("Armement")]
    [SerializeField] private Arme armeScript;

    [Header("Références Scène / Prefab")]
    [SerializeField] private Transform player;

    [Header("Patrouille (Réglage par ennemi dans le wagon)")]
    [SerializeField] private float distancePatrouille = 4f;
    [SerializeField] private float multiplicateurVitessePatrouille = 0.6f;
    [SerializeField] private float tempsPausePatrouille = 1.2f;
    [SerializeField] private float margePerteCible = 5f;
    [SerializeField] private float vitesseRotation = 8f;

    private NavMeshAgent agent;
    private AnimationEnnemi animationEnnemi;
    private EnnemiBatte dataBatte;
    private EnnemiWinchester dataWinchester;

    private Etat etatActuel = Etat.Patrouille;
    private Vector3 pointA;
    private Vector3 pointB;
    private bool vaVersB = true;
    private float timerPause;
    private float tempsProchaineAttaque;
    private EnnemiAudio ennemiAudio;

    public EnnemiData Data => data;

    private float DistancePerteCible => data != null ? data.distanceDetection + margePerteCible : 15f;
    private PlayerHealth playerHealth;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animationEnnemi = GetComponent<AnimationEnnemi>();
        ennemiAudio = GetComponent<EnnemiAudio>();
        if (armeScript == null) armeScript = GetComponentInChildren<Arme>();

        if (player == null)
        {
            GameObject objetPlayer = GameObject.FindGameObjectWithTag("Player");
            if (objetPlayer != null) player = objetPlayer.transform;
        }

        playerHealth = player.GetComponent<PlayerHealth>();

        InitialiserDepuisData();
    }

    private void InitialiserDepuisData()
    {
        if (data == null)
        {
            Debug.LogError($"Aucun EnnemiData assigné sur {gameObject.name} !");
            return;
        }

        dataBatte = data as EnnemiBatte;
        dataWinchester = data as EnnemiWinchester;

        animationEnnemi?.Initialiser(data);
    }

    void Start()
    {
        if (data == null) return;

        pointA = transform.position;
        pointB = pointA + transform.forward * distancePatrouille;

        if (NavMesh.SamplePosition(pointB, out NavMeshHit hit, 1.5f, NavMesh.AllAreas))
            pointB = hit.position;

        DemarrerPatrouille();
    }

    void Update()
    {
        if (data == null || player == null) return;

        if(playerHealth != null && playerHealth.IsDead)
        {
            if(etatActuel != Etat.Patrouille) DemarrerPatrouille();

            GererPatrouille(Mathf.Infinity);
            return;
        }

        float distancePlayer = Vector3.Distance(transform.position, player.position);

        switch (etatActuel)
        {
            case Etat.Patrouille:
                GererPatrouille(distancePlayer);
                break;

            case Etat.Poursuite:
                GererPoursuite(distancePlayer);
                break;

            case Etat.Attaque:
                GererAttaque(distancePlayer);
                break;
        }
    }

    private void GererPatrouille(float distancePlayer)
    {
        if (distancePlayer <= data.distanceDetection && ALigneDeVue())
        {
            if (dataWinchester != null) PasserEnAttaque();
            else if (dataBatte != null) PasserEnPoursuite();
            return;
        }

        if (!agent.pathPending && agent.remainingDistance <= 0.25f)
        {
            timerPause += Time.deltaTime;
            if (timerPause >= tempsPausePatrouille)
            {
                timerPause = 0f;
                vaVersB = !vaVersB;
                agent.SetDestination(vaVersB ? pointB : pointA);
            }
        }
    }

    private void GererPoursuite(float distancePlayer)
    {
        if (dataBatte == null) return;

        if (distancePlayer > DistancePerteCible)
        {
            DemarrerPatrouille();
            return;
        }

        if (distancePlayer <= dataBatte.attackRange)
        {
            PasserEnAttaque();
            return;
        }

        agent.isStopped = false;
        agent.SetDestination(player.position);
    }

    private void GererAttaque(float distancePlayer)
    {
        if (distancePlayer > DistancePerteCible)
        {
            DemarrerPatrouille();
            return;
        }

        RegarderPlayer();

        if (dataWinchester != null)
        {
            if (armeScript != null && distancePlayer <= dataWinchester.fireRange && ALigneDeVue())
            {
                if (Time.time >= tempsProchaineAttaque)
                {
                    Vector3 cibleTorse = player.position + Vector3.up * 1.2f;
                    Vector3 directionTir = (cibleTorse - armeScript.PositionPointDeTir()).normalized;

                    if (armeScript.Tirer(directionTir))
                    {
                        tempsProchaineAttaque = Time.time + data.cooldownAttaque;
                        animationEnnemi?.Attaquer();
                    }
                }
            }
        }
        else if (dataBatte != null)
        {
            if (distancePlayer > dataBatte.attackRange + 0.4f)
            {
                PasserEnPoursuite();
                return;
            }

            if (Time.time >= tempsProchaineAttaque)
            {
                tempsProchaineAttaque = Time.time + data.cooldownAttaque;
                animationEnnemi?.Attaquer();
                ennemiAudio?.JouerMeleeSwing();

                AppliquerDegatsMelee();
            }
        }
    }

    public void AppliquerDegatsMelee()
    {
        if (dataBatte == null || player == null) return;

        if (Vector3.Distance(transform.position, player.position) <= dataBatte.attackRange + 0.5f)
        {
            PlayerHealth playerHealthScript = player.GetComponent<PlayerHealth>();
            if (playerHealthScript != null) {
                playerHealthScript.TakeDamage(dataBatte.degat);
                ennemiAudio?.JouerMeleeImpact();
            }
        }
    }

    private void DemarrerPatrouille()
    {
        etatActuel = Etat.Patrouille;
        agent.isStopped = false;
        agent.speed = data.vitesse * multiplicateurVitessePatrouille;
        agent.stoppingDistance = 0f;
        agent.SetDestination(vaVersB ? pointB : pointA);

        animationEnnemi?.DefinirVisee(false);
    }

    private void PasserEnPoursuite()
    {
        etatActuel = Etat.Poursuite;
        agent.isStopped = false;
        agent.speed = data.vitesse;

        float arret = Mathf.Min(dataBatte.distanceSuivie, dataBatte.attackRange * 0.85f);
        agent.stoppingDistance = arret;
        agent.SetDestination(player.position);
    }

    private void PasserEnAttaque()
    {
        etatActuel = Etat.Attaque;
        agent.isStopped = true;
        agent.ResetPath();

        animationEnnemi?.DefinirVisee(true);
    }

    private void RegarderPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion cible = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, cible, vitesseRotation * Time.deltaTime);
        }
    }

    private bool ALigneDeVue()
    {
        Vector3 origine = transform.position + Vector3.up * 1.4f;
        Vector3 cible = player.position + Vector3.up * 1.2f;
        Vector3 direction = cible - origine;
        float distance = direction.magnitude;

        if (Physics.Raycast(origine, direction.normalized, out RaycastHit hit, distance, ~0, QueryTriggerInteraction.Ignore))
        {
            bool voitPlayer = hit.transform == player;
            Debug.DrawLine(origine, hit.point, voitPlayer ? Color.green : Color.red);
            return voitPlayer;
        }

        Debug.DrawLine(origine, cible, Color.green);
        return true;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 depart = Application.isPlaying ? pointA : transform.position;
        Vector3 fin = Application.isPlaying ? pointB : transform.position + transform.forward * distancePatrouille;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(depart, fin);
        Gizmos.DrawSphere(depart, 0.12f);
        Gizmos.DrawSphere(fin, 0.12f);

        if (data != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, data.distanceDetection);

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, DistancePerteCible);
        }
    }
}