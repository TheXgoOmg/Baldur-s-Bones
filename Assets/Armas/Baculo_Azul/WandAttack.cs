using System;
using UnityEngine;

public class WandAttack : MonoBehaviour
{
    [Header("Configuración de Disparo")]
    [SerializeField] private GameObject proyectilPrefab; 
    [SerializeField] private Transform firePoint;
    [SerializeField] private Animator animator;
    [SerializeField] private GameObject character;

    private WeaponInfo weaponInfo;

    private void Start()
    {
        weaponInfo = GetComponent<WeaponInfo>();
        weaponInfo.Nivel = PlayerPrefs.GetInt("WandLevel", 1);
        PlayerPrefs.GetInt("WandLevel", weaponInfo.Nivel);
        weaponInfo.Damage = PlayerPrefs.GetInt("WandDamage", 15);
        PlayerPrefs.SetInt("WandDamage", weaponInfo.Damage);
        weaponInfo.DistanciaMaxima = PlayerPrefs.GetFloat("WandDistanciaMaxima", 10f);
        PlayerPrefs.SetFloat("WandDistanciaMaxima", weaponInfo.DistanciaMaxima);
        weaponInfo.VelocidadProyectil = PlayerPrefs.GetFloat("WandVelocidadProyectil", 1f);
        PlayerPrefs.SetFloat("WandVelocidadProyectil", weaponInfo.VelocidadProyectil);
        weaponInfo.CooldownAttack = PlayerPrefs.GetFloat("WandCooldown", 2f);
        PlayerPrefs.SetFloat("WandCooldown", weaponInfo.CooldownAttack);
        PlayerPrefs.Save();
    }
    
    public void Disparar()
    {
        if (proyectilPrefab != null && gameObject.CompareTag("CurrentWeapon"))
        {
            GameObject proyectil = Instantiate(proyectilPrefab, firePoint.position,Quaternion.identity);
            
            Vector3 direccion = character.transform.forward;
            direccion.y = 0;
            direccion = direccion.normalized;
            
            ProyectilLogica logica = proyectil.GetComponent<ProyectilLogica>();
            if (logica != null)
            {
                logica.Configurar(weaponInfo.Damage, weaponInfo.VelocidadProyectil, weaponInfo.DistanciaMaxima, direccion);
            }
        }   
    }
}
