using UnityEditor;
using UnityEngine;

public class Arme : MonoBehaviour
{
    [SerializeField] private Transform pointDeTir;
    [SerializeField] private float cadenceTir = 0.2f;
    [SerializeField] private int degats = 15;
    [SerializeField] private GameObject amoPrefab;

    private float tempsNextTir;
    public bool PeutTirer() => Time.time >= tempsNextTir;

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
            amoScript.ConfigurerDegats(degats, dir);
        }

        return true;
    }
}
