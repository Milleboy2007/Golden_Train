using UnityEngine;

[RequireComponent(typeof(Animator))]
public class AnimationPlayer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;

    [Header("Reglages")]
    [SerializeField] private float vitesseCourse = 5f;
    [SerializeField] private float lissageVitesse = 0.08f;
    [SerializeField] private string tagEchelle = "Echelle";

    private static readonly int ParametreVitesse = Animator.StringToHash("Vitesse");
    private static readonly int ParametreInteraction = Animator.StringToHash("Interaction");
    private static readonly int ParametreDegats = Animator.StringToHash("Degats");
    private static readonly int ParametrePunch = Animator.StringToHash("Punch");
    private static readonly int ParametreJump = Animator.StringToHash("Jump");
    private static readonly int ParametreIsAiming = Animator.StringToHash("isAiming");
    private static readonly int ParametreDie = Animator.StringToHash("Die");
    private static readonly int ParametreIsClimbing = Animator.StringToHash("isClimbing");

    private bool isAiming = false;
    private bool isClimbing = false;
    private Vector3 dernierePosition;
    private float vitesseNormalisee;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        dernierePosition = transform.position;
    }

    private void FixedUpdate()
    {
        Vector3 deplacement = transform.position - dernierePosition;
        deplacement.y = 0f;
        dernierePosition = transform.position;

        float vitesseActuelle = deplacement.magnitude / Time.fixedDeltaTime;
        vitesseNormalisee = Mathf.InverseLerp(0f, vitesseCourse, vitesseActuelle);
    }

    private void Update()
    {
        animator.SetFloat(ParametreVitesse, vitesseNormalisee, lissageVitesse, Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(tagEchelle))
            SetClimbing(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(tagEchelle))
            SetClimbing(false);
    }

    public void SetClimbing(bool state)
    {
        isClimbing = state;
        animator.SetBool(ParametreIsClimbing, state);
    }

    public bool GetClimbingState() => isClimbing;

    public void JouerInteraction() => animator.SetTrigger(ParametreInteraction);
    public void JouerDegats() => animator.SetTrigger(ParametreDegats);
    public void JouerPunch() => animator.SetTrigger(ParametrePunch);
    public void JouerJump() => animator.SetTrigger(ParametreJump);

    public void JouerMort()
    {
        SwitchAim(false);
        SetClimbing(false);
        animator.ResetTrigger(ParametreDegats);
        animator.SetTrigger(ParametreDie);
    }

    public void SwitchAim(bool newState)
    {
        animator.SetBool(ParametreIsAiming, newState);
        isAiming = newState;
    }

    public bool getAimingState() => isAiming;
}