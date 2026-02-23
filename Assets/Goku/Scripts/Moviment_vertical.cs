using UnityEngine;
using UnityEngine.InputSystem;

public class Moviment_vertical : MonoBehaviour, IVelocitat, IInfo
{
    CharacterController cc_goku;

    [SerializeField] float f_impuls_bot = 7f;
    public float F_impuls_bot { get { return f_impuls_bot; } set { f_impuls_bot = Mathf.Max(value, 0f); } }

    Vector3 v3_l_velocitat_total = Vector3.zero;

    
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

    public Vector3 V3_g_velocitat()
    {
        //bot
        if (raycastHit.collider != null)
        {
            v3_l_velocitat_total = Vector3.zero;
            if (inputActions.Player.Jump.IsPressed())
            {
                v3_l_velocitat_total = new Vector3(0f, f_impuls_bot, 0f);
            }               
        }

        if ((cc_goku.collisionFlags & CollisionFlags.Above) != 0)
        {
            v3_l_velocitat_total = Vector3.zero;
        }

        //gravetat
        v3_l_velocitat_total += Physics.gravity * Time.deltaTime;

        return transform.TransformVector( v3_l_velocitat_total );
    }
    public void Reinicia()
    {
        v3_l_velocitat_total = Vector3.zero;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cc_goku = GetComponent<CharacterController>();

        Gestos_Pantalla gestos_Pantalla = FindAnyObjectByType<Gestos_Pantalla>();
        //if (gestos_Pantalla != null)
         //   gestos_Pantalla.A_Botar += Jump;
    }

    private void OnDestroy()
    {
        Gestos_Pantalla gestos_Pantalla = FindAnyObjectByType<Gestos_Pantalla>();
        //if (gestos_Pantalla != null)
           // gestos_Pantalla.A_Botar -= Jump();
    }

    RaycastHit raycastHit;
    public void Info_Impacte_Superficie(RaycastHit hitInfo)
    {
        raycastHit = hitInfo;
    }
}
