using UnityEngine;
using UnityEngine.InputSystem;


public class Moviment_Cub : MonoBehaviour
{ 

    private float f_sensibilidad;
    private float f_altura_extra = 0.1f;
    private InputSystem_Actions inputActions;
    [SerializeField] private SoundManager soundManager;
    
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

    CharacterController cc_goku;

    Vector3 v3_posicio_inicial = Vector3.zero;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cc_goku = GetComponent<CharacterController>();
        v3_posicio_inicial = transform.position;
    }

    Vector3 v3_l_velocitat_total = Vector3.zero;


    // Update is called once per frame>
    void Update()
    {
        ObtenerSensibilidadDinamica();
        
        //aplicar velocitat total
        Vector3 v3_g_velocitat_total = Vector3.zero ;

        RaycastHit rchit;
        
        float sphereRadius = cc_goku.radius * 0.5f;
        Physics.SphereCast(transform.position,sphereRadius, Vector3.down, out rchit, (cc_goku.height / 2) - sphereRadius + f_altura_extra);

        foreach (IInfo info in GetComponents<IInfo>())
        {
            MonoBehaviour monob = info as MonoBehaviour;
            if (monob.enabled)
            {
                    info.Info_Impacte_Superficie(rchit);
            }
        }
        
        foreach (IInfo info in GetComponentsInChildren<IInfo>())
        {
            MonoBehaviour monob = info as MonoBehaviour;
            if (monob.enabled)
            {
                   info.Info_Impacte_Superficie(rchit);
            }
        }

        foreach (IVelocitat ivelocitat in GetComponents<IVelocitat>())
        {
            MonoBehaviour  monob =  ivelocitat as MonoBehaviour;
            if(monob.enabled ) 
                v3_g_velocitat_total += ivelocitat.V3_g_velocitat();
        }

        if (v3_g_velocitat_total.magnitude > 0.001f) 
        {
            Vector3 movDir = v3_g_velocitat_total.normalized;
    
            // 2. Calculamos cuánto se alinea con el frente del personaje
            // dot será 1 (alante), 0 (lado), -1 (atrás)
            float dot = Vector3.Dot(transform.forward, movDir);

            float multiplicador = 1.0f;

            if (dot >= 0) {
                // Transición de Lado (0.80) a Frente (1.0)
                multiplicador = Mathf.Lerp(0.80f, 1.0f, dot);
            } else {
                // Transición de Atrás (0.65) a Lado (0.05
                // Usamos Abs(dot) porque el dot aquí es negativo
                multiplicador = Mathf.Lerp(0.80f, 0.65f, Mathf.Abs(dot));
            }

            // 3. Aplicamos el multiplicador a la velocidad total
            v3_g_velocitat_total *= multiplicador;
        }
        
        cc_goku.Move(v3_g_velocitat_total * Time.deltaTime);

        if (rchit.collider is not null)
        {
            if (Touchscreen.current == null)
            {
                Vector2 lookInput = inputActions.Player.Look.ReadValue<Vector2>();
                transform.Rotate(Vector3.up, lookInput.x * f_sensibilidad, Space.Self);
            }
            else
            {
                foreach (var touch in Touchscreen.current.touches)
                {
                    if (touch.isInProgress && touch.startPosition.x.value > Screen.width * 0.4f)
                    {
                        transform.Rotate(Vector3.up, touch.delta.x.value * f_sensibilidad, Space.Self);
                        break;
                    }
                }
            }
        }
    }
    
    void ObtenerSensibilidadDinamica()
    {
        if (Touchscreen.current is null)
        {
            if (Gamepad.current is null)
            {
                // Sens PC
                f_sensibilidad = 0.25f;
            }
            else
            {
                // Sens mando
                f_sensibilidad = 1.5f;
            }
        }
        else
        {
            // Sens movil
            f_sensibilidad = 0.2f;
        }
    }
}
