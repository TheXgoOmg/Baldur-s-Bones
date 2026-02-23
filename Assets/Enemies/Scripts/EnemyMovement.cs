using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] public Transform objetivo;
    private NavMeshAgent agent;
    public bool puedeMover = true;
    private EnemyAnimationController animController;

    private float velocidadGiro = 8f;

    [Header("Configuración de Velocidad")]
    public float velocidadCorrer = 5f;
    public float velocidadCaminar = 2f;
    public float velocidadQuieto = 0f;
    
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        
        //animator = GetComponent<Animator>();

        // Intenta buscarlo si no lo asignaste en el Inspector
        if (animController == null)
        {
            animController = GetComponent<EnemyAnimationController>();
        }

        // Si después de buscar sigue siendo nulo, lanza un error claro
        if (animController == null)
        {
            Debug.LogError("¡Falta el script EnemyAnimationController en " + gameObject.name + "!");
        }
    }

    void Update()
    {
        Debug.DrawRay(transform.position + Vector3.up * 0.5f, agent.velocity, Color.green);

        // Opcional: Dibujar una línea hacia el destino final (el "path")
        if (agent.hasPath) {
            Debug.DrawLine(transform.position, agent.destination, Color.blue);
        }
        
        
        NavMeshHit posicionObjetivo;

        if (NavMesh.SamplePosition(objetivo.position, out posicionObjetivo, 1f, NavMesh.AllAreas))
        {

            float distancia = Vector3.Distance(transform.position, objetivo.position);

            if (objetivo != null)
            {
                agent.SetDestination(posicionObjetivo.position);
            }


            if (puedeMover && animController != null)
            {
                Vector3 direccion = posicionObjetivo.position - transform.position;
                direccion.y = 0;

                if (direccion != Vector3.zero && distancia <= 5f)
                {
                    Quaternion rotacionObjetivo = Quaternion.LookRotation(direccion);

                    // Aplicamos el giro suave usando Slerp
                    transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo,
                        velocidadGiro * Time.deltaTime);
                }
            }

            if (puedeMover == false)
            {
                agent.speed = velocidadQuieto;
                animController.SetMovementSpeed(0f);
            }
            else if (distancia >= 5f)
            {
                agent.speed = velocidadCorrer;
                animController.SetMovementSpeed(1f);
            }
            else if (distancia < 5f && distancia > agent.stoppingDistance)
            {
                agent.speed = velocidadCaminar;
                animController.SetMovementSpeed(0.5f);
            }
            else if (distancia <= agent.stoppingDistance)
            {
                animController.SetMovementSpeed(0f);
            }
        }
    }

    void ActivarMovimiento()
    {
        puedeMover = true;
    }

    void DesactivarMovimiento()
    {
        puedeMover = false;
    }
}