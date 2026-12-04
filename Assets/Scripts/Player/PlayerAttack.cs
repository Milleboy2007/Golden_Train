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
    private PlayerAudio playerAudioScript;

    void Awake()
    {
        animationPlayerScript = GetComponent<AnimationPlayer>();
        playerAudioScript = GetComponent<PlayerAudio>();
        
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
        playerAudioScript?.JouerMeleeSwing();

        if(meleePoint == null) {
            Debug.Log("MeleePoint non assigner dans PlayerAttack!");
            return;
        }

        Collider[] objetsTouches = Physics.OverlapSphere(meleePoint.position, attackRange);
        bool aToucheEnnemi = false;
        foreach(Collider objet in objetsTouches)
        {
            if(!objet.CompareTag("Enemy")) continue;
            aToucheEnnemi = true;
            Debug.Log($"Coup au corps-a-corps sur {objet.name} pour {meleeDegat} degats!");

            objet.GetComponent<EnnemiHealth>()?.TakeDamage(meleeDegat);
        }

        if(aToucheEnnemi) playerAudioScript?.JouerMeleeImpact();
    }

    void OnDisable()
    {
        animationPlayerScript?.SwitchAim(false);
        cameraSuivie?.DefinirVisee(false);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(meleePoint.position, attackRange);       
    }
}
