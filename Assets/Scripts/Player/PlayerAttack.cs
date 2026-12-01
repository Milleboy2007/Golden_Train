using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Armement")]
    [SerializeField] private Arme armeScript;

    [Header("Combat Melee")]
    [SerializeField] private float meleeRate = 0.6f;
    [SerializeField] private int meleeDegat = 15;
    [SerializeField] private Transform meleePoint;
    [SerializeField] private float attackRange = 0.8f;

    [Header("Autre")]
    [SerializeField] private Transform cameraTransform;
    private AnimationPlayer animationPlayerScript;
    private CameraSuivie cameraSuivie;
    private float tempsProchaineMelee = 0f;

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

        if(Input.GetKeyDown(KeyCode.Q) && !animationPlayerScript.getAimingState()) AttaqueMelee();
    }

    void AttaqueDistance()
    {
        if(InventoryManager.Instance == null|| armeScript == null) return;
        if(InventoryManager.Instance.GetAmmoCount() <= 0)
        {
            armeScript.JouerSonVide();
            return;
        }

        if (armeScript.Tirer(cameraTransform.forward))
        {
            InventoryManager.Instance.UseAmmo();
        }
    }

    void AttaqueMelee()
    {
        if (Time.time < tempsProchaineMelee) return;
        tempsProchaineMelee = Time.time + meleeRate;
        animationPlayerScript.JouerPunch();

        if(meleePoint == null) {
            Debug.Log("MeleePoint non assigner dans PlayerAttack!");
            return;
        }

        Collider[] objetsTouches = Physics.OverlapSphere(meleePoint.position, attackRange);

        foreach(Collider objet in objetsTouches)
        {
            if(!objet.CompareTag("Enemy")) continue;
            Debug.Log($"Coup au corps-a-corps sur {objet.name} pour {meleeDegat} degats!");

            //TODO: Enlever la vie
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(meleePoint.position, attackRange);       
    }
}
