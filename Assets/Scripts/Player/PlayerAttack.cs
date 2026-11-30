using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Armement")]
    [SerializeField]
    private Arme armeScript;

    [Header("Autre")]
    [SerializeField] private Transform cameraTransform; // Référence à la caméra
    private AnimationPlayer animationPlayerScript;
    private CameraSuivie cameraSuivie;

    void Awake()
    {
        animationPlayerScript = GetComponent<AnimationPlayer>();
        
        // Si aucune caméra n'est assignée dans l'inspecteur, on prend la caméra principale
        if (cameraTransform == null) cameraTransform = Camera.main.transform;
        if(armeScript == null) armeScript = GetComponentInChildren<Arme>();
        cameraSuivie = cameraTransform.GetComponent<CameraSuivie>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetButtonDown("Fire2")) {
            animationPlayerScript.SwitchAim(true);
            cameraSuivie?.DefinirVisee(true);
        }
        if(Input.GetButtonUp("Fire2")) {
            animationPlayerScript.SwitchAim(false);
            cameraSuivie?.DefinirVisee(false);
        }

        if(Input.GetButtonDown("Fire1") && armeScript != null && animationPlayerScript.getAimingState()) AttaqueDistance();

        if(Input.GetKeyDown(KeyCode.Q)) animationPlayerScript.JouerPunch();
    }

    void AttaqueDistance()
    {
        if(InventoryManager.Instance.GetAmmoCount() <= 0 || armeScript == null) return;

        if (armeScript.Tirer(cameraTransform.forward))
        {
            InventoryManager.Instance.UseAmmo();
        }
    }
}
