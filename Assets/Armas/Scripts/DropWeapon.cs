using UnityEngine;
using System.Collections;

public class DropWeapon : MonoBehaviour
{
    private Collider boxCollider;

    public void Awake()
    {
        boxCollider = GetComponent<Collider>();
        
        if (boxCollider == null)
            boxCollider = GetComponentInChildren<BoxCollider>();
    }
    
    private void Start()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
            col.enabled = true;
        }
    }
    
    public void ActivateColliderWithDelay(float delay)
    {
        StartCoroutine(EnableColliderRoutine(delay));
    }

    private IEnumerator EnableColliderRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        
        //boxCollider.enabled = true;
    }
}
