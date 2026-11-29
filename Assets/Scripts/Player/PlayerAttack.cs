using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Armement")]
    [SerializeField]
    private Arme armeScript;

    [Header("Autre")]
    [SerializeField] private Transform cameraTransform; // Référence à la caméra
    private AnimationPlayer animationPlayerScript;


    void Awake()
    {
        animationPlayerScript = GetComponent<AnimationPlayer>();
        
        // Si aucune caméra n'est assignée dans l'inspecteur, on prend la caméra principale
        if (cameraTransform == null) cameraTransform = Camera.main.transform;
        if(armeScript == null) armeScript = GetComponentInChildren<Arme>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetButtonDown("Fire2")) animationPlayerScript.SwitchAim(true);
        if(Input.GetButtonUp("Fire2")) animationPlayerScript.SwitchAim(false);

        if(Input.GetButtonDown("Fire1") && armeScript != null && animationPlayerScript.getAimingState()) AttaqueDistance();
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
