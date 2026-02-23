using UnityEngine;

public class Espenta_RB : MonoBehaviour
{
    public float f_fuerza = 5f;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody rb = hit.gameObject.GetComponent<Rigidbody>();

        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = (hit.transform.position - transform.position).normalized * f_fuerza;
        }
    }
}
