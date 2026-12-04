using System.Collections;
using UnityEditor.Timeline.Actions;
using UnityEngine;

public class Arme : MonoBehaviour
{
    [Header("Tir")]
    [SerializeField] private Transform pointDeTir;
    [SerializeField] private float cadenceTir = 0.2f;
    [SerializeField] private int degats = 15;
    [SerializeField] private GameObject amoPrefab;

    [Header("Effets")]
    [SerializeField] private Light lumiereFlash;
    [SerializeField] private float dureeFlash = 0.05f;
    [SerializeField] private ParticleSystem particulesFlash;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip sonTir;
    [SerializeField] private AudioClip sonVide;
    [SerializeField, Range(0f, 1f)] private float volumeTir = 0.8f;
    [SerializeField] private float pitchMin = 0.94f;
    [SerializeField] private float pitchMax = 1.06f;

    private Coroutine flashCoroutine;

    private float tempsNextTir;
    public bool PeutTirer() => Time.time >= tempsNextTir;
    public Vector3 PositionPointDeTir() => pointDeTir.position;
    public bool Tirer(Vector3 direction)
    {
        if(!PeutTirer() || amoPrefab == null || pointDeTir == null) return false;

        tempsNextTir = Time.time + cadenceTir;

        Vector3 dir = direction.normalized;
        Quaternion rotaBalle = Quaternion.LookRotation(dir) * Quaternion.Euler(90f, 0f, 0f);

        GameObject newBalle = Instantiate(amoPrefab, pointDeTir.position, rotaBalle);
        AmoScript amoScript = newBalle.GetComponent<AmoScript>();

        if(amoScript != null)
        {
            amoScript.ConfigurerDegats(degats, dir, transform.root.tag);
        }

        JouerFlash();
        JouerSon(sonTir, volumeTir);

        return true;
    }

    private void JouerFlash()
    {
        if(particulesFlash != null)
        {
            particulesFlash.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            particulesFlash.Play();
        }

        if(lumiereFlash != null)
        {
            if(flashCoroutine != null) StopCoroutine(flashCoroutine);
            flashCoroutine = StartCoroutine(FlashLumiereCoroutine());
        }
    }

    private IEnumerator FlashLumiereCoroutine()
    {
        lumiereFlash.enabled = true;
        yield return new WaitForSeconds(dureeFlash);
        lumiereFlash.enabled = false;
        flashCoroutine = null;
    }

    private void JouerSon(AudioClip clip, float vol)
    {
        if(audioSource == null || clip == null) return;
        audioSource.pitch = Random.Range(pitchMin, pitchMax);
        audioSource.PlayOneShot(clip, vol);
    }

    public void JouerSonVide()
    {
        if(!PeutTirer()) return;
        tempsNextTir = Time.time + cadenceTir;
        JouerSon(sonVide, volumeTir * 0.7f);
    }
}
