using TMPro;
using UnityEngine;

public class MarketSystem : MonoBehaviour
{
    [SerializeField] private SoundManager soundManager;
    private AudioSource audioSource;
    [SerializeField] private UIManager uiManager;
    private int PlayerUpgradeCost;
    private int DaggerUpgradeCost;
    private int WandUpgradeCost;
    private int PlayerLevel;
    private int DaggerLevel;
    private int WandLevel;
    [SerializeField] private GameObject coinsObject;
    private CoinsSystem coinsSystem;
    // Player
    private int incrMaxHealth = 10;
    // Dagger
    private int incrDaggerDamage = 2;
    private float decrDaggerCooldown = -0.1f;
    // Wand
    private int incrWandDamage = 2;
    private float incrWandMaxDist = 0.5f;
    private float incrWandVel = 0.4f;
    private float decrWandCooldown = -0.1f;
    
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        
        coinsSystem = coinsObject.GetComponent<CoinsSystem>();
        // ==========================================
        // MONEDAS
        // ==========================================
        int coins = PlayerPrefs.GetInt("BoneCoins", 0);
        coinsSystem.Quantity = coins;

        // ==========================================
        // PLAYER
        // ==========================================
        PlayerLevel = PlayerPrefs.GetInt("PlayerLevel", 1);
        int pMaxHealth = PlayerPrefs.GetInt("PlayerMaxHealth",100);
        PlayerPrefs.SetInt("PlayerMaxHealth", pMaxHealth);
        PlayerUpgradeCost = PlayerPrefs.GetInt("PlayerUpgradeCost", RecalcularCoste(5, 1.2f, 1));

        uiManager.UpdatePlayerLevel(PlayerLevel);
        uiManager.UpdatePlayerMaxHealth(pMaxHealth, pMaxHealth + incrMaxHealth); // Valor actual -> Sugerido
        uiManager.UpdatePlayerCost(PlayerUpgradeCost);

        // ==========================================
        // DAGGER (DAGA)
        // ==========================================
        DaggerLevel = PlayerPrefs.GetInt("DaggerLevel", 1);
        int dDamage = PlayerPrefs.GetInt("DaggerDamage", 25);
        PlayerPrefs.SetInt("DaggerDamage", dDamage);
        float dCooldown = PlayerPrefs.GetFloat("DaggerCooldown", 2f);
        PlayerPrefs.SetFloat("DaggerCooldown", dCooldown);
        DaggerUpgradeCost = PlayerPrefs.GetInt("DaggerUpgradeCost", RecalcularCoste(5, 1.2f, 1));

        uiManager.UpdateDaggerLevel(DaggerLevel);
        uiManager.UpdateDaggerDamage(dDamage, dDamage + incrDaggerDamage);
        uiManager.UpdateDaggerCooldown(dCooldown, dCooldown + decrDaggerCooldown);
        uiManager.UpdateDaggerCost(DaggerUpgradeCost);

        // ==========================================
        // WAND (VARITA)
        // ==========================================
        WandLevel = PlayerPrefs.GetInt("WandLevel", 1);
        int wDamage = PlayerPrefs.GetInt("WandDamage", 15);
        PlayerPrefs.SetInt("WandDamage", wDamage);
        float wDist = PlayerPrefs.GetFloat("WandDistanciaMaxima", 10f);
        PlayerPrefs.SetFloat("WandDistanciaMaxima", wDist);
        float wVel = PlayerPrefs.GetFloat("WandVelocidadProyectil", 1f);
        PlayerPrefs.SetFloat("WandVelocidadProyectil", wVel);
        float wCooldown = PlayerPrefs.GetFloat("WandCooldown", 2f);
        PlayerPrefs.SetFloat("WandCooldown", wCooldown);
        WandUpgradeCost = PlayerPrefs.GetInt("WandUpgradeCost", RecalcularCoste(5, 1.2f, 1));

        uiManager.UpdateWandLevel(WandLevel);
        uiManager.UpdateWandDamage(wDamage, wDamage + incrWandDamage);
        uiManager.UpdateWandDistancia(wDist, wDist + incrWandMaxDist);
        uiManager.UpdateWandVelocidad(wVel, wVel + incrWandVel);
        uiManager.UpdateWandCooldown(wCooldown, wCooldown + decrWandCooldown);
        uiManager.UpdateWandCost(WandUpgradeCost);
        
        PlayerPrefs.Save();
    }

    public void UpgradePlayer()
    {
        int subtract = PlayerPrefs.GetInt("PlayerUpgradeCost", 5);
        bool exitoso = coinsSystem.SubtractCoins(subtract);
        Clicado(exitoso);
        if (exitoso)
        {
            PlayerLevel += 1;
            PlayerPrefs.SetInt("PlayerLevel", PlayerLevel);
            uiManager.UpdatePlayerLevel(PlayerLevel);
            int maxHealth = PlayerPrefs.GetInt("PlayerMaxHealth");
            int newMaxHealth = maxHealth + incrMaxHealth;
            PlayerPrefs.SetInt("PlayerMaxHealth", newMaxHealth);
            uiManager.UpdatePlayerMaxHealth(newMaxHealth, newMaxHealth + incrMaxHealth);
            int nuevoCoste = RecalcularCoste(5, 1.4f, PlayerLevel);
            PlayerPrefs.SetInt("PlayerUpgradeCost", nuevoCoste);
            uiManager.UpdatePlayerCost(nuevoCoste);
            PlayerPrefs.Save();
        }
        else
        {
            // reproducir sonido error
        }
    }

    public void UpgradeDagger()
    {
        int subtract = PlayerPrefs.GetInt("DaggerUpgradeCost", 5);
        bool exitoso = coinsSystem.SubtractCoins(subtract);
        Clicado(exitoso);
        if (exitoso)
        {
            DaggerLevel += 1;
            PlayerPrefs.SetInt("DaggerLevel", DaggerLevel);
            uiManager.UpdateDaggerLevel(DaggerLevel);
            
            int daggerDamage = PlayerPrefs.GetInt("DaggerDamage");
            int newDaggerDamage = daggerDamage + incrDaggerDamage;
            PlayerPrefs.SetInt("DaggerDamage", newDaggerDamage);
            uiManager.UpdateDaggerDamage(newDaggerDamage, newDaggerDamage + incrDaggerDamage);
            
            if (PlayerPrefs.GetFloat("DaggerCooldown") > 0.5f)
            {
                float dCooldown = PlayerPrefs.GetFloat("DaggerCooldown");
                float newDCooldown = dCooldown + decrDaggerCooldown;
                PlayerPrefs.SetFloat("DaggerCooldown", newDCooldown);
                uiManager.UpdateDaggerCooldown(newDCooldown, newDCooldown + decrDaggerCooldown);
            }
            
            int nuevoCoste = RecalcularCoste(5, 1.4f, DaggerLevel);
            PlayerPrefs.SetInt("DaggerUpgradeCost", nuevoCoste);
            uiManager.UpdateDaggerCost(nuevoCoste);
            PlayerPrefs.Save();
            
        }
        else
        {
            // reproducir sonido error
        }
    }

    public void UpgradeWand()
    {
        int subtract = PlayerPrefs.GetInt("WandUpgradeCost", 5);
        bool exitoso = coinsSystem.SubtractCoins(subtract);
        Clicado(exitoso);
        if (exitoso)
        {
            WandLevel += 1;
            PlayerPrefs.SetInt("WandLevel", WandLevel);
            uiManager.UpdateWandLevel(WandLevel);
            
            int wDamage = PlayerPrefs.GetInt("WandDamage");
            int newWDamage = wDamage + incrWandDamage;
            PlayerPrefs.SetInt("WandDamage", newWDamage);
            uiManager.UpdateWandDamage(newWDamage, newWDamage + incrWandDamage);
            
            float wDistMax = PlayerPrefs.GetFloat("WandDistanciaMaxima");
            float newWDistMax = wDistMax + incrWandMaxDist;
            PlayerPrefs.SetFloat("WandDistanciaMaxima", newWDistMax);
            uiManager.UpdateWandDistancia(newWDistMax, newWDistMax);
            
            float wVel = PlayerPrefs.GetFloat("WandVelocidadProyectil");
            float newWVel = wVel + incrWandVel;
            PlayerPrefs.SetFloat("WandVelocidadProyectil", newWVel);
            uiManager.UpdateWandVelocidad(newWVel, newWVel + incrWandVel);
            
            if (PlayerPrefs.GetFloat("WandCooldown") > 0.5f)
            {
                float wCooldown = PlayerPrefs.GetFloat("WandCooldown");
                float newWCooldown = wCooldown + decrWandCooldown;
                PlayerPrefs.SetFloat("WandCooldown", newWCooldown);
                uiManager.UpdateWandCooldown(newWCooldown, newWCooldown + decrWandCooldown);
            }
            int nuevoCoste = RecalcularCoste(5, 1.4f, WandLevel);
            PlayerPrefs.SetInt("WandUpgradeCost", nuevoCoste);
            uiManager.UpdateWandCost(nuevoCoste);
            PlayerPrefs.Save();
        }
        else
        {
            // reproducir sonido error
        }
    }

    public int RecalcularCoste(int cBase, float multiplicador, int nivel)
    {
        int coste = (int) (cBase * Mathf.Pow(multiplicador, nivel - 1));
        return coste;
    }

    public void Clicado(bool exitoso)
    {
        if (exitoso)
        {
            audioSource.PlayOneShot(soundManager.successUpgrade.clip);
        }
        else
        {
            audioSource.PlayOneShot(soundManager.failedUpgrade.clip);
        }
    }
}
