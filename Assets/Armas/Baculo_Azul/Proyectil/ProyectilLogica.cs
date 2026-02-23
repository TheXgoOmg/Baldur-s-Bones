using UnityEngine;

public class ProyectilLogica : MonoBehaviour
{
    private int _damage;
    private float _distanciaMax;
    private Vector3 _posInicial;
    private bool _configurado = false;

    public void Configurar(int damage, float vel, float dist, Vector3 dir)
    {
        _damage = damage;
        _distanciaMax = dist;
        _posInicial = transform.position;

        Rigidbody rb = GetComponent<Rigidbody>();
        rb.linearVelocity = dir * vel;
        
        _configurado = true;
    }

    void Update()
    {
        if (!_configurado) return;
        
        Destroy(gameObject, 5f);

        if (Vector3.Distance(_posInicial, transform.position) >= _distanciaMax)
        {
            DestruirDistancia();
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            EnemyHealthSystem healthSystem = other.gameObject.GetComponent<EnemyHealthSystem>();
            if (healthSystem != null)
            {
                healthSystem.TakeDamage(_damage);
            }
            DestruirColision();
        }
    }

    private void DestruirColision()
    {
        Destroy(gameObject);
    }

    private void DestruirDistancia()
    {
        Destroy(gameObject);
    }
}
