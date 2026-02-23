using UnityEngine;

public class Plataforma : MonoBehaviour
{
    [SerializeField] GameObject go_plataforma;
    [SerializeField] Transform t_punt_1;
    [SerializeField] Transform t_punt_2;

    [SerializeField] float f_velociat = 3f;


    Vector3 v3_objectiu = Vector3.zero;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        v3_objectiu = t_punt_1.position;
    }

    // Update is called once per frame
    void Update()
    {

        if (go_plataforma.transform.position == t_punt_1.position) v3_objectiu = t_punt_2.position;
        if (go_plataforma.transform.position == t_punt_2.position) v3_objectiu = t_punt_1.position;

        go_plataforma.transform.position = 
            Vector3.MoveTowards(go_plataforma.transform.position, v3_objectiu, f_velociat * Time.deltaTime);

    }
}
