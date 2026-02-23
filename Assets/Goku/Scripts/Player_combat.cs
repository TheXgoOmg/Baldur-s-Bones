using UnityEngine;
using UnityEngine.InputSystem;

public class Player_combat : MonoBehaviour
{
    public MusicTrack combatTrack;
    private Coger_Arma detector;
    private Collider weaponCollider;
    private WeaponInfo weaponInfo;

    [Header("Sistema de Ataque")]
    private InputSystem_Actions inputActions;
    [SerializeField] private Animaciones animaciones;

    private void Awake()
    {
        inputActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }

    private void Start()
    {
        detector = GetComponentInChildren<Coger_Arma>();
    }

    void Update()
    {
        if (inputActions.Player.Attack.WasPressedThisFrame())
        {
            weaponInfo = detector.WeaponInfo;
            if (weaponInfo != null)
            {
                animaciones.AnimacionAtaque(weaponInfo.CooldownAttack);
            }
        }
    }
    
    public void EnableDamage() 
    {
        // Accedemos al GameObject del arma actual guardado en el detector
        if (detector != null && detector.CurrentWeapon != null)
        {
            Collider col = detector.CurrentWeapon.GetComponent<Collider>();
            if (col != null) 
            {
                col.enabled = true;
            }
        }
    }

    public void DisableDamage() 
    {
        if (detector != null && detector.CurrentWeapon != null)
        {
            Collider col = detector.CurrentWeapon.GetComponent<Collider>();
            if (col != null) 
            {
                col.enabled = false;
            }
        }
    }

    public void PlayCombatMusic()
    {
        if (combatTrack != null && MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayTrack(combatTrack);
        }
    }
}
