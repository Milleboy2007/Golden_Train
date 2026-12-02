using UnityEngine;

public abstract class EnnemiData : ScriptableObject
{
    [Header("Visuel & Animation")]
    public RuntimeAnimatorController animControl;

    [Header("Combat")]
    public int vieMax = 100;
    public float vitesse = 3.5f;
    public float cooldownAttaque = 1.5f;
    public float distanceDetection = 10f;
}