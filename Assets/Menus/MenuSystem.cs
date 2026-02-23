using System;
using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.InputSystem;

public class MenuSystem : MonoBehaviour
{
    [SerializeField] private MusicManager musicManager;
    [SerializeField] private GameObject botonDefault;
        
    private void Start()
    {
        NavegacionMando(botonDefault);
    }

    public void NavegacionMando(GameObject boton)
    {
        if (Gamepad.current != null)
        {
            EventSystem.current.SetSelectedGameObject(boton);
        }
        else
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    public void Jugar()
    {
        DesactivarCursor();
        StartCoroutine(CambiarEscenaConRetraso("Principal", 1));
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayTrack(MusicManager.Instance.GameplayMusic);
        }
        else
        {
            Debug.LogError("No se encontró el MusicManager en la escena.");
        }
    }

    public void MenuPrincipal()
    {
        ActivarCursor();
        StartCoroutine(CambiarEscenaConRetraso("Menu", 1));
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayTrack(MusicManager.Instance.MenuMusic);
        }
        else
        {
            Debug.LogError("No se encontró el MusicManager en la escena.");
        }
    }

    public void GameOver()
    {
        ActivarCursor();
        StartCoroutine(MostrarGameOver("GameOver", 1f));
        Debug.Log("Navegacion Mando");
        NavegacionMando(botonDefault);
    }

    public void Market()
    {
        ActivarCursor();
        StartCoroutine(CambiarEscenaConRetraso("Market", 1));
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayTrack(MusicManager.Instance.MarketMusic);
        }
        else
        {
            Debug.LogError("No se encontró el MusicManager en la escena.");
        }
    }
    
    public void Salir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
    
    private IEnumerator CambiarEscenaConRetraso(string escena, float velocidad)
    {
        yield return new WaitForSeconds(1.3f);

        SceneManager.LoadScene(escena);
        CambiarVelocidad(velocidad);
        
    }

    private IEnumerator MostrarGameOver(string escena, float velocidad)
    {
        yield return new WaitForSeconds(1.3f);

        SceneManager.LoadScene(escena, LoadSceneMode.Additive);
        CambiarVelocidad(velocidad);
    }

    private void CambiarVelocidad(float velocidad)
    {
        Time.timeScale = velocidad;
    }

    private void DesactivarCursor()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void ActivarCursor()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}
