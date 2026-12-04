using UnityEngine;
using UnityEngine.AI;

public class AnimationEnnemi : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private Animator animator;
    [SerializeField] private float lissageVitesse = 0.1f;

    private static readonly int ParamSpeed = Animator.StringToHash("Speed");
    private static readonly int ParamIsAiming = Animator.StringToHash("isAiming");
    private static readonly int ParamAttack = Animator.StringToHash("Attack");
    private static readonly int ParamGetHit = Animator.StringToHash("getHit");
    private static readonly int ParamDie = Animator.StringToHash("Die");

    private NavMeshAgent agent;
    private EnnemiData data;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        agent = GetComponent<NavMeshAgent>();
    }

    public void Initialiser(EnnemiData ennemiData)
    {
        data = ennemiData;

        if (animator == null) animator = GetComponentInChildren<Animator>();

        if (animator != null && data != null && data.animControl != null) animator.runtimeAnimatorController = data.animControl;
    }

    void Update()
    {
        if (animator == null || agent == null) return;

        float vitesseMax = Mathf.Max(agent.speed, 0.01f);
        float vitesseNormalisee = Mathf.Clamp01(agent.velocity.magnitude / vitesseMax);
        animator.SetFloat(ParamSpeed, vitesseNormalisee, lissageVitesse, Time.deltaTime);
    }

    public void DefinirVisee(bool vise)
    {
        if (animator == null) return;

        if (data is EnnemiWinchester) animator.SetBool(ParamIsAiming, vise);
    }

    public void Attaquer()
    {
        if (animator == null) return;
        animator.SetTrigger(ParamAttack);
    }

    public void JouerDegats()
    {
        if (animator == null) return;
        animator.SetTrigger(ParamGetHit);
    }

    public void JouerMort()
    {
        if (animator == null) return;
        animator.SetTrigger(ParamDie);
    }
}