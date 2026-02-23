using System.Net;
using UnityEngine;

public class DealDamage : MonoBehaviour
{
    private BoxCollider weaponCollider;
    [SerializeField] private PlayerHealthSystem playerHealthSystem;
    [SerializeField] private int damage;
    private int defaultDamage;
    private bool atacado = false;

    public int DefaultDamage
    {
        get => defaultDamage;
    }
    
    public int Damage
    {
        get => damage;
        set => damage = value;
    }

    public PlayerHealthSystem PlayerHealthSystem
    {
        get => playerHealthSystem;
        set => playerHealthSystem = value;
    }


    private void Start()
    {
        defaultDamage = damage;
        weaponCollider = gameObject.GetComponent<BoxCollider>();
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (!atacado && other.CompareTag("Player"))
        {
            playerHealthSystem.TakeDamage(damage);
            
            atacado = true;
        }
    }

    public void EnableDamage()
    {
        if (weaponCollider != null)
        {
            weaponCollider.enabled = true;
        }
    }

    public void DisableDamage()
    {
        if (weaponCollider != null)
        {
            weaponCollider.enabled = false;
            atacado = false;
        }
    }
}
