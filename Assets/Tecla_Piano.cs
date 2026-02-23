using UnityEngine;
using UnityEngine.EventSystems;

public class Tecla_Piano : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    Color color_original;

    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("Tecla polsada");
        GetComponent<Renderer>().material.color = Color.red;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Debug.Log("Tecla lliberada");
        GetComponent<Renderer>().material.color = color_original;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        color_original = GetComponent<Renderer>().material.color;
    }

    // Update is called once per frame
    void Update()
    {
        
    }




}
