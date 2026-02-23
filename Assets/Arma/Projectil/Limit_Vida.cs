using UnityEngine;

public class Limit_Vida : MonoBehaviour
{
    public float f_temps_vida = 2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("Final_vida", f_temps_vida);
    }

    void Final_vida()
    {
        Destroy(gameObject);
    }

}
