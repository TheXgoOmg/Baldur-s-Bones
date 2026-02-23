using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    // Singleton: permite acceder al UIManager con UIManager.Instance

    [Header("Paneles de UI")]
    [SerializeField] private GameObject mobileControls;
    [SerializeField] private GameObject takeButtonMobile;
    [SerializeField] private GameObject PickUp_Weapon_PC;
    [SerializeField] private GameObject Replace_Weapon_PC;
    [SerializeField] private GameObject PickUp_Weapon_Mando;
    [SerializeField] private GameObject Replace_Weapon_Mando;
    [SerializeField] private GameObject HealthBar;
    
    [Header("Wave")]
    [SerializeField] private TextMeshProUGUI WaveText;
    
    [Header("Monedas")]
    [SerializeField] private GameObject boneCoinsCanvas;

    [Header("Player Stats")]
    [SerializeField] private TextMeshProUGUI playerLevelText;
    [SerializeField] private TextMeshProUGUI playerMaxHealthText;
    [SerializeField] private TextMeshProUGUI playerCostText;

    [Header("Dagger Stats")]
    [SerializeField] private TextMeshProUGUI daggerLevelText;
    [SerializeField] private TextMeshProUGUI daggerDamageText;
    [SerializeField] private TextMeshProUGUI daggerCooldownText;
    [SerializeField] private TextMeshProUGUI daggerCostText;

    [Header("Wand Stats")]
    [SerializeField] private TextMeshProUGUI wandLevelText;
    [SerializeField] private TextMeshProUGUI wandDamageText;
    [SerializeField] private TextMeshProUGUI wandDistanciaMaxText;
    [SerializeField] private TextMeshProUGUI wandVelocidadText;
    [SerializeField] private TextMeshProUGUI wandCooldownText;
    [SerializeField] private TextMeshProUGUI wandCostText;

    public void Start()
    {
        if (Touchscreen.current == null && mobileControls != null)
        {
            SetMobileControlsActive(false);
        }
        else
        {
            SetMobileControlsActive(true);
        }
    }

    public void ShowHealthBar(bool state)
    {
        HealthBar.SetActive(state);
    }
    
    public void ShowCoinsCanvas(bool state)
    {
        boneCoinsCanvas.SetActive(state);
    }

    public void SetMobileControlsActive(bool state)
    {
        if (mobileControls != null)
            mobileControls.SetActive(state);
    }

    public void ShowMobileTakeButton(bool state)
    {
        if (takeButtonMobile != null)
            takeButtonMobile.SetActive(state);
    }

    public void ShowPickUpPC(bool state)
    {
        if (PickUp_Weapon_PC != null)
            PickUp_Weapon_PC.SetActive(state);
    }
    
    public void ShowReplacePC(bool state)
    {
        if (Replace_Weapon_PC != null)
            Replace_Weapon_PC.SetActive(state);
    }
    
    public void ShowPickUpMando(bool state)
    {
        if (PickUp_Weapon_Mando != null)
            PickUp_Weapon_Mando.SetActive(state);
    }
    
    public void ShowReplaceMando(bool state)
    {
        if (Replace_Weapon_Mando != null)
            Replace_Weapon_Mando.SetActive(state);
    }

    public void ShowWaveText(bool state)
    {
        if (WaveText != null)
            WaveText.gameObject.SetActive(state);
    }

    public void UpdateWaveText(int waveN) => WaveText.text = "Oleada: " + waveN;
    
    // ==========================================
    // MÉTODOS DE ACTUALIZACIÓN
    // ==========================================

    // --- MONEDAS ---
    //public void UpdateCoinText(int quantity) => boneCoinsText.text = quantity.ToString();

    // --- PLAYER ---
    public void UpdatePlayerLevel(int actual) => 
        playerLevelText.text = "Nivel " + actual.ToString();
    public void UpdatePlayerMaxHealth(int actual, int nuevo) => 
        playerMaxHealthText.text = $"Vida: {actual} -> {nuevo}";
    public void UpdatePlayerCost(int quantity) => 
        playerCostText.text = quantity.ToString();

    // --- DAGGER ---
    public void UpdateDaggerLevel(int actual) => 
        daggerLevelText.text = "Nivel " + actual.ToString();
    public void UpdateDaggerDamage(int actual, int nuevo) => 
        daggerDamageText.text = $"Daño: {actual} -> {nuevo}";
    public void UpdateDaggerCooldown(float actual, float nuevo) => 
        daggerCooldownText.text = $"Cooldown: {actual:F1}s -> {nuevo:F1}s";
    public void UpdateDaggerCost(int quantity) => 
        daggerCostText.text = quantity.ToString();

    // --- WAND ---
    public void UpdateWandLevel(int actual) => 
        wandLevelText.text = "Nivel " + actual.ToString();
    public void UpdateWandDamage(int actual, int nuevo) => 
        wandDamageText.text = $"Daño: {actual} -> {nuevo}";
    public void UpdateWandDistancia(float actual, float nuevo) => 
        wandDistanciaMaxText.text = $"Distancia: {actual:F1} -> {nuevo:F1}";
    public void UpdateWandVelocidad(float actual, float nuevo) => 
        wandVelocidadText.text = $"Velocidad: {actual:F1} -> {nuevo:F1}";
    public void UpdateWandCooldown(float actual, float nuevo) => 
        wandCooldownText.text = $"Cooldown: {actual:F1}s -> {nuevo:F1}s";
    public void UpdateWandCost(int quantity) => 
        wandCostText.text = quantity.ToString();
}