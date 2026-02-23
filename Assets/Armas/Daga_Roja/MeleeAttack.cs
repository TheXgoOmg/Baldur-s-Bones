using System;
using UnityEditor;
using UnityEngine;

public class MeleeAttack : MonoBehaviour
{
    private WeaponInfo weaponInfo;

    private void Start()
    {
        weaponInfo = GetComponent<WeaponInfo>();
        weaponInfo.Nivel = PlayerPrefs.GetInt("DaggerLevel", 1);
        PlayerPrefs.GetInt("DaggerLevel", weaponInfo.Nivel);
        weaponInfo.Damage = PlayerPrefs.GetInt("DaggerDamage", 25);
        PlayerPrefs.SetInt("DaggerDamage", weaponInfo.Damage);
        weaponInfo.CooldownAttack = PlayerPrefs.GetFloat("DaggerCooldown", 2f);
        PlayerPrefs.SetFloat("DaggerCooldown", weaponInfo.CooldownAttack);
        GetComponent<Collider>().enabled = false;
        PlayerPrefs.Save();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(!other.CompareTag("Enemy") || !gameObject.CompareTag("CurrentWeapon"))
            return;
        
        EnemyHealthSystem healthSystem = other.gameObject.GetComponent<EnemyHealthSystem>();
        if (healthSystem != null)
        {
            healthSystem.TakeDamage(weaponInfo.Damage);
        }
    }
}
