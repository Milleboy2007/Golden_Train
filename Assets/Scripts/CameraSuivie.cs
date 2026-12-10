using UnityEngine;
using UnityEngine.Rendering;

public class CameraSuivie : MonoBehaviour
{
    [Header("Paramètres TPS")]
    [SerializeField] private Transform player;
    [SerializeField] private float distanceWithPlayer = 5f;
    [SerializeField] private float mouseDPI = 3f;
    [SerializeField] private Vector3 highDecal = new Vector3(0f, 1.5f, 0f);
    [SerializeField] private float minAngle = -20f;
    [SerializeField] private float maxAngle = 60f;
    [SerializeField] private float fovTPS = 60f;

    [Header("Paramètres Visée FPS")]
    [SerializeField] private Vector3 fpsDecal = new Vector3(0f, 1.65f, 0f);
    [SerializeField] private float fpsMouseDPI = 1.8f;
    [SerializeField] private float minAngleFPS = -70f;
    [SerializeField] private float maxAngleFPS = 70f;
    [SerializeField] private float fovFPS = 48f;
    [SerializeField] private float vitesseTransition = 12f;

    [Header("Visuel FPS")]
    [SerializeField] private GameObject viseurUI;

    private Camera cam;
    private float rotationX = 0f;
    private float rotationY = 0f;

    private bool estEnVisee;
    private float distanceActuelle;
    private Vector3 decalActuel;
    private float minAngleActuel;
    private float maxAngleActuel;

    void Awake()
    {
        cam = GetComponent<Camera>();
        distanceActuelle = distanceWithPlayer;
        decalActuel = highDecal;
        minAngleActuel = minAngle;
        maxAngleActuel = maxAngle;

        if (viseurUI != null) viseurUI.SetActive(false);
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void DefinirVisee(bool actif)
    {
        estEnVisee = actif;

        if (viseurUI != null) viseurUI.SetActive(estEnVisee);
    }

    private void LateUpdate()
    {
        if (player == null || Time.timeScale == 0f) return;

        // 1. Lire la souris avec la sensibilité adaptée au mode
        float dpi = estEnVisee ? fpsMouseDPI : mouseDPI;
        rotationX += Input.GetAxis("Mouse X") * dpi;
        rotationY -= Input.GetAxis("Mouse Y") * dpi;

        // 2. Lisser les limites verticales pour éviter un à-coup en quittant le mode FPS
        float t = vitesseTransition * Time.deltaTime;
        minAngleActuel = Mathf.Lerp(minAngleActuel, estEnVisee ? minAngleFPS : minAngle, t);
        maxAngleActuel = Mathf.Lerp(maxAngleActuel, estEnVisee ? maxAngleFPS : maxAngle, t);
        rotationY = Mathf.Clamp(rotationY, minAngleActuel, maxAngleActuel);

        // 3. Lisser la distance, la hauteur (yeux vs épaules) et le zoom (FOV)
        float distanceCible = estEnVisee ? 0f : distanceWithPlayer;
        Vector3 decalCible = estEnVisee ? fpsDecal : highDecal;

        distanceActuelle = Mathf.Lerp(distanceActuelle, distanceCible, t);
        decalActuel = Vector3.Lerp(decalActuel, decalCible, t);

        if (cam != null)
        {
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, estEnVisee ? fovFPS : fovTPS, t);
        }

        // 4. Appliquer la rotation et la position
        Quaternion rotationCamera = Quaternion.Euler(rotationY, rotationX, 0f);
        Vector3 positionVisee = player.position + decalActuel;
        Vector3 positionCamera = positionVisee - (rotationCamera * Vector3.forward * distanceActuelle);

        transform.rotation = rotationCamera;
        transform.position = positionCamera;
    }
}