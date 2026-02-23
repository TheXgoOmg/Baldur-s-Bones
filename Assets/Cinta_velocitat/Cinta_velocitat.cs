using UnityEngine;

public class Cinta_velocitat : MonoBehaviour,IVelocitat
{
    [SerializeField] float f_velocitat = 10f;

    public void Reinicia()
    {
        throw new System.NotImplementedException();
    }

    public Vector3 V3_g_velocitat()
    {
        return transform.forward * f_velocitat;
    }

}
