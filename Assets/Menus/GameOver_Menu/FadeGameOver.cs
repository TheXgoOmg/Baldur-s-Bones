using UnityEngine;
using System.Collections;
using UnityEditor;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CanvasGroup))] // Esto obliga a que el Panel tenga un Canvas Group
public class FadeGameOver : MonoBehaviour
{
    private CanvasGroup cg;
    [SerializeField] private float tiempoAparicion;
    
    void Awake()
    {
        cg = GetComponent<CanvasGroup>();
        cg.alpha = 0;
        cg.interactable = false;
        cg.blocksRaycasts = false;
    }

    void Start()
    {
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        float tiempo = 0;
        while (tiempo < tiempoAparicion)
        {
            tiempo += Time.unscaledDeltaTime; // Funciona aunque el juego esté pausado
            cg.alpha = tiempo / tiempoAparicion;
            yield return null;
        }
        
        cg.alpha = 1;
        cg.interactable = true;
        cg.blocksRaycasts = true;
    }
}