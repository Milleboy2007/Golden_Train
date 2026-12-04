using UnityEngine;
using UnityEngine.AI;

public class EnnemiAudio : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    
    [Header("Pas")]
    [SerializeField] private AudioClip[] sonsPas;
    [SerializeField] private float intervallePas = 0.45f;
    [SerializeField] private float vitesseReference = 3.5f;
    [SerializeField, Range(0f, 1f)] private float volumePas = 0.5f;

    [Header("Corps-a-corps (Batte)")]
    [SerializeField] private AudioClip sonMeleeSwing;
    [SerializeField] private AudioClip sonMeleeImpact;
    [SerializeField, Range(0f, 1f)] private float volumeMelee = 0.8f;

    [Header("Variation")]
    [SerializeField] private float pitchMin = 0.92f;
    [SerializeField] private float pitchMax = 1.08f;

    private NavMeshAgent agent;
    private float timerPas;

    void Awake()
    {
        if(audioSource == null) audioSource = GetComponent<AudioSource>();
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (agent == null || !agent.enabled || agent.isStopped)
        {
            timerPas = intervallePas * 0.7f;
            return;
        }

        float vitesse = agent.velocity.magnitude;
        if (vitesse <= 0.15f)
        {
            timerPas = intervallePas * 0.7f;
            return;
        }

        // Accélère naturellement les pas en poursuite et les ralentit en patrouille
        float ratioVitesse = vitesseReference > 0f ? Mathf.Clamp(vitesse / vitesseReference, 0.5f, 1.5f) : 1f;
        timerPas += Time.deltaTime * ratioVitesse;

        if (timerPas >= intervallePas)
        {
            JouerPas();
            timerPas = 0f;
        }
    }

    private void JouerSon(AudioClip clip, float vol)
    {
        if (audioSource == null || clip == null) return;

        audioSource.pitch = Random.Range(pitchMin, pitchMax);
        audioSource.PlayOneShot(clip, vol);
    }

    public void JouerPas()
    {
        if (sonsPas == null || sonsPas.Length == 0) return;

        AudioClip clip = sonsPas[Random.Range(0, sonsPas.Length)];
        JouerSon(clip, volumePas);
    }

    public void JouerMeleeSwing() => JouerSon(sonMeleeSwing, volumeMelee);
    public void JouerMeleeImpact() => JouerSon(sonMeleeImpact, volumeMelee);
}
