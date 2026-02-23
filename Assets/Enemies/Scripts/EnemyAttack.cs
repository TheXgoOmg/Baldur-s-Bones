using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyAttack : MonoBehaviour
{
    private NavMeshAgent agent;
    private EnemyAnimationController animator;
    private Transform objetivo;
    public float cooldownAttack = 5f;
    public float cooldownHit = 1f;
    public bool puedeAtacar = true;
    
    void Start()
    {
        animator = GetComponent<EnemyAnimationController>();
        objetivo = GetComponent<EnemyMovement>().objetivo;
    }

    void Update()
    {
        if (animator != null && objetivo != null && puedeAtacar)
        {
            float distancia = Vector3.Distance(transform.position, objetivo.position);

            if (distancia < 5 && puedeAtacar)
            {
                DecidirAtaque();
            }
        }
    }
    
    public void DecidirAtaque() {
        
        int indiceAtaque = Random.Range(1, 5);

        switch (indiceAtaque) {
            case 1:
                animator.PlaySlash01();
                break;
            case 2:
                animator.PlaySlash02();
                break;
            case 3:
                animator.PlayStab();
                break;
            case 4:
                animator.PlayScream();
                break;
        }

        StartCoroutine(EsperarParaAtacar());
    }
    
    IEnumerator EsperarParaAtacar() {
        puedeAtacar = false;
    
        yield return new WaitForSeconds(3f);
    
        puedeAtacar = true;
    }
}
