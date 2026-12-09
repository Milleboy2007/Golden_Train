using TMPro;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    [SerializeField]
    private int med_BottleCollected = 0;
    [SerializeField]
    private int ammo_Reserve = 0;

    [SerializeField]
    public TMP_Text AmmoHUD;
    [SerializeField]
    public TMP_Text HealthHUD;

    private PlayerHealth playerHealth;

    private void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        UpdateHUD();
        Instance = this;
    }
    public void AddHealthBottle(int valeur)
    {
        med_BottleCollected += valeur;
        Debug.Log($"Health Bottle : {med_BottleCollected}");
        UpdateHUD();

    }

    public void UseHealthBottle()
    {
        
        if (med_BottleCollected < 1)
        {
            Debug.Log("No Health Bottle");
        }
        else
        {
            Debug.Log("Health Bottle used");
            playerHealth.AddHealth(25);
            med_BottleCollected -= 1;
        }
        UpdateHUD();
    }

    public void AddAmmo(int valeur)
    {
        ammo_Reserve += valeur;
        Debug.Log($"Ammo : {ammo_Reserve}");
        UpdateHUD();
    }

    public void UseAmmo()
    {
        if (ammo_Reserve > 0)
        {
            ammo_Reserve -= 1;
            Debug.Log("Ammo used");
        }
        else
        {
            Debug.Log("No Ammo");
        }
        UpdateHUD();
    }

    public int GetAmmoCount()
    {
        return ammo_Reserve;
    }

    private void UpdateHUD()
    {
        if(AmmoHUD != null) AmmoHUD.text = $": {ammo_Reserve}";
        if(HealthHUD != null) HealthHUD.text = $": {med_BottleCollected}";
    }
}
