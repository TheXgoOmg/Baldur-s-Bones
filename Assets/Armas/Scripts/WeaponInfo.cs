using UnityEngine;

public class WeaponInfo : MonoBehaviour
{
    private int nivel = 1;
    
    [Header("Estadísticas por Defecto del Proyectil")] 
    private int damage = 15;
    private float cooldownAttack = 2f;
    private float velocidadProyectil = 1f;
    private float distanciaMaxima = 10f;

    public int Nivel
    {
        get => nivel;
        set => nivel = value;
    }

    public int Damage
    {
        get => damage;
        set => damage = value;
    }

    public float VelocidadProyectil
    {
        get => velocidadProyectil;
        set => velocidadProyectil = value;
    }

    public float DistanciaMaxima
    {
        get => distanciaMaxima;
        set => distanciaMaxima = value;
    }

    public float CooldownAttack
    {
        get => cooldownAttack;
        set => cooldownAttack = value;
    }
}