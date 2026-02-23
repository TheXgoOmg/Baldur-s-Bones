using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Moviment_teclat : MonoBehaviour, IVelocitat, IInfo
{
    CharacterController cc_goku;

    [SerializeField] float f_velocitat = 0;
    
    private InputSystem_Actions inputActions;

    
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
    
    void Start()
    {
        cc_goku = GetComponent<CharacterController>();
    } 
    


    public float F_velocitat
    {
        get { return f_velocitat; }
        set { f_velocitat = Mathf.Max(value, 0f); }
    }
    
    Vector3 v3_g_velocitat_total = Vector3.zero;

    public Vector3 V3_g_velocitat()
    {
        // velocitat horitzontal
        if( raycastHit.collider  != null)
        {
            Vector3 v3_l_velocitat_total = Vector3.zero;

            Vector2 v2_move = inputActions.Player.Move.ReadValue<Vector2>();

            v3_l_velocitat_total = new Vector3(v2_move.x, 0, v2_move.y);

            //sistema global
            v3_g_velocitat_total = Vector3.ProjectOnPlane( 
                transform.TransformVector(v3_l_velocitat_total), raycastHit.normal);

            v3_g_velocitat_total += v3_g_velocitat_total.normalized * f_velocitat;
        }

        return  v3_g_velocitat_total;
    }

    public void Reinicia()
    {
        v3_g_velocitat_total = Vector3.zero;
    }

    RaycastHit raycastHit;
    public void Info_Impacte_Superficie(RaycastHit hitInfo)
    {
        raycastHit = hitInfo;
    }
}
