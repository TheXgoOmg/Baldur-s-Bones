using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Coger_Arma : MonoBehaviour
{
    [SerializeField] private GameObject weaponHolder;
    private GameObject currentWeapon = null;
    [SerializeField] private float activateColliderDelay;
    [SerializeField] private UIManager uiManager;
    private InputSystem_Actions inputActions;
    private WandAttack wandAttack;
    private WeaponInfo weaponInfo;

    public WeaponInfo WeaponInfo
    {
        get => weaponInfo;
    }

    public GameObject CurrentWeapon
    {
        get => currentWeapon;
        set => currentWeapon = value;
    }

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

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Weapon"))
        {
            if (Touchscreen.current != null)
            {
                uiManager.ShowMobileTakeButton(true);
            }
            
            if (currentWeapon == null)
            {
                if (Gamepad.current != null && Touchscreen.current == null)
                {
                    uiManager.ShowPickUpMando(true);
                }
                else if (Gamepad.current == null && Touchscreen.current == null)
                {
                    uiManager.ShowPickUpPC(true);
                }
            }
            else
            {
                if (Gamepad.current != null && Touchscreen.current == null)
                {
                    uiManager.ShowReplaceMando(true);
                }
                else if (Gamepad.current == null && Touchscreen.current == null)
                {
                    uiManager.ShowReplacePC(true);
                }
            }
            
            if (inputActions.Player.Interact.WasPressedThisFrame() && currentWeapon == null)
            {
                colocar_Arma(other);
                uiManager.ShowPickUpPC(false);
                uiManager.ShowPickUpMando(false);
                uiManager.ShowMobileTakeButton(false);
            }

            if (inputActions.Player.Replace.WasPressedThisFrame())
            {
                if (currentWeapon != null)
                {
                    soltar_Arma(currentWeapon);
                    colocar_Arma(other);
                    uiManager.ShowReplacePC(false);
                    uiManager.ShowReplaceMando(false);
                    uiManager.ShowMobileTakeButton(false);
                }
            }
        }
    }
    
    

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Weapon"))
        {
            uiManager.ShowPickUpPC(false);
            uiManager.ShowReplacePC(false);
            uiManager.ShowPickUpMando(false);
            uiManager.ShowReplaceMando(false);
            uiManager.ShowMobileTakeButton(false);
        }
    }
    
    private void colocar_Arma(Collider other)
    {
        other.gameObject.tag = "CurrentWeapon";

        Transform equipPosition = other.transform.Find("EquipPosition");
        Transform equipRotation = other.transform.Find("EquipRotation");

        other.gameObject.transform.SetParent(weaponHolder.transform);
        
        //other.transform.localRotation = Quaternion.Euler(97.82199f,20.15199f,108.745f);
        other.transform.localRotation = equipRotation.localRotation;

        //other.transform.localPosition = new Vector3(-0.18f,0.126f,0.03f);
        other.transform.localPosition = equipPosition.localPosition;

        currentWeapon = other.gameObject;
        currentWeapon.gameObject.GetComponent<BoxCollider>().enabled = false;

        weaponInfo = currentWeapon.GetComponent<WeaponInfo>();
    }

    private void soltar_Arma(GameObject current)
    {
        current.GetComponent<DropWeapon>().ActivateColliderWithDelay(activateColliderDelay);
        
        currentWeapon.gameObject.GetComponent<BoxCollider>().enabled = true;

        StartCoroutine(CambiarTagConRetraso(currentWeapon, "Weapon", 0.1f));
            
        currentWeapon = null;
        
        current.transform.SetParent(null);
        
        current.transform.rotation = Quaternion.identity;
        //current.transform.position += transform.forward * 1.5f;

        weaponInfo = null;

    }

    private IEnumerator CambiarTagConRetraso(GameObject objeto, string tag, float tiempo)
    {
        yield return new WaitForSeconds(tiempo);
        objeto.tag = tag;
    }
}
