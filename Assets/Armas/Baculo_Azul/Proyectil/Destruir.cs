using UnityEngine;

public class VidaProyectil : MonoBehaviour
{
    [SerializeField] private float distanciaMaxima = 20f;
    private Vector3 posicionInicial;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        float distanciaRecorrida = Vector3.Distance(posicionInicial, transform.position);

        if (distanciaRecorrida > distanciaMaxima)
        {
            Destruir();
        }
    }
    
    void Destruir()
    {
        Destroy(gameObject);
    }

}
