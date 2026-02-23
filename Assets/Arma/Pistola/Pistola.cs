using UnityEngine;

public class Pistola : MonoBehaviour,IArma
{
    public GameObject go_projectil;
    public Transform T_boca;

    public void Agarrar(Transform t_ma)
    {
        transform.parent = t_ma;
        transform.position = t_ma.position;
        transform.rotation = t_ma.rotation;
    }

    public bool Carraga(int i_numero_projectils)
    {
        throw new System.NotImplementedException();
    }

    public bool Disparar()
    {
        if (go_projectil == null)   
            return false;

        Instantiate(go_projectil, T_boca.position,T_boca.rotation);
        
        return true;
    }

    public void Soltar()
    {
        transform.parent = null;
    }
   
}
