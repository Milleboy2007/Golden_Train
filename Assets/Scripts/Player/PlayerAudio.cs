using UnityEngine;

public class PlayerAudio : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    [Header("Pas")]
    [SerializeField] private AudioClip[] sonsPas;
    [SerializeField] private float intervallePas = 0.45f;
    [SerializeField, Range(0f, 1f)] private float volumePas = 0.5f;

    [Header("Saut")]
    [SerializeField] private AudioClip sonSaut;
    [SerializeField, Range(0f, 1f)] private float volumeSaut = 0.7f;

    [Header("Corps-a-corps")]
    [SerializeField] private AudioClip sonMeleeSwing;
    [SerializeField] private AudioClip sonMeleeImpact;
    [SerializeField, Range(0f, 1f)] private float volumeMelee = 0.8f;

    [Header("Variation")]
    [SerializeField] private float pitchMin = 0.92f;
    [SerializeField] private float pitchMax = 1.08f;

    private float timerPas;

    void Awake()
    {
        if(audioSource == null) audioSource = GetComponent<AudioSource>();
    }

    public void MettreAJourPas(bool enMouvement, bool auSol, float deltaTime)
    {
        if(!enMouvement || !auSol)
        {
            timerPas = intervallePas * 0.7f;
            return;
        }

        timerPas += deltaTime;
        if(timerPas >= intervallePas)
        {
            JouerPas();
            timerPas = 0f;
        }
    }

    private void JouerSon(AudioClip clip, float vol)
    {
        if(audioSource == null || clip == null) return;

        audioSource.pitch = Random.Range(pitchMin, pitchMax);
        audioSource.PlayOneShot(clip, vol);
    }

    public void JouerPas()
    {
        if(sonsPas == null || sonsPas.Length == 0) return;

        AudioClip clip = sonsPas[Random.Range(0, sonsPas.Length)];
        JouerSon(clip, volumePas);
    }
    public void JouerSaut() => JouerSon(sonSaut, volumeSaut);
    public void JouerMeleeSwing() => JouerSon(sonMeleeSwing, volumeMelee);
    public void JouerMeleeImpact() => JouerSon(sonMeleeImpact, volumeMelee);


}
