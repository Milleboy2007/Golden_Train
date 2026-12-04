using UnityEngine;

[CreateAssetMenu(fileName = "EnnemiBatte", menuName = "Scriptable Objects/EnnemiBatte")]
public class EnnemiBatte: EnnemiData
{
    [Header("Stat de batte")]
    public int degat = 20;
    public float attackRange = 2f;
    public float distanceSuivie = 2f;
}