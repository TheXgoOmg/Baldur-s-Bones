using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.InputSystem;

public class Dispar : MonoBehaviour
{
    public Transform T_ma;
    [SerializeField]   Transform t_arma = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (t_arma != null)
            {               
                t_arma.GetComponent<IArma>().Disparar();
            }
        }

        if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            if (t_arma != null)
            {
                Debug.Log("Soltar");
                t_arma.GetComponent<IArma>().Soltar();
                t_arma = null;
            }
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        IArma iarma = hit.gameObject.GetComponent<IArma>();
        if (iarma != null && t_arma == null)
        {
            t_arma = hit.transform;
            iarma.Agarrar(T_ma);
        }
    }
}
