using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerHealthSystem : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    private int health;
    private bool isDead = false;
    private int level;
    [SerializeField] private Player_Healthbar healthBar;
    [SerializeField] private UIManager uiManager;
    private Animaciones animaciones;
    private Moviment_Cub movementScript;
    private Player_combat player_combat;
    private AudioSource audioSource;
    [SerializeField] private SoundManager soundManager;
    private MusicManager musicManager;

    public bool IsDead => isDead;

    public void Start()
    {
        audioSource = GetComponent<AudioSource>();
        level = PlayerPrefs.GetInt("PlayerLevel", 1);
        PlayerPrefs.GetInt("PlayerLevel", level);
        maxHealth = PlayerPrefs.GetInt("PlayerMaxHealth", 100);
        PlayerPrefs.SetInt("PlayerMaxHealth", maxHealth);
        health = maxHealth;
        animaciones = GetComponentInChildren<Animaciones>();
        movementScript = GetComponent<Moviment_Cub>();
        player_combat = GetComponent<Player_combat>();
        PlayerPrefs.Save();
    }

    public int Level
    {
        get => level;
    }

    public int MaxHealth
    {
        get => maxHealth;
    }

    public int Health
    {
        get => health;
        set
        {
            health = value;
            healthBar.UpdateHealthbar(health, maxHealth);
        }
    }

    public void TakeDamage(int amount)
    {
        
        if (isDead) return;

        health -= amount;
        
        audioSource.PlayOneShot(soundManager.hitPlayer.clip);
        
        healthBar.UpdateHealthbar(health,maxHealth);

        if (health <= 0)
        {
            Morir();
        }

        /*
        else if (animator != null)
        {
            animator.PlayTakeDamage();
        }
        */

        void Morir()
        {
            isDead = true;
            animaciones.IsDead();
            animaciones.StartDeath();

            movementScript.enabled = false;
            player_combat.enabled = false;
            uiManager.SetMobileControlsActive(false);
            uiManager.ShowCoinsCanvas(false);
            uiManager.ShowHealthBar(false);
            
            if (MusicManager.Instance != null)
            {
                MusicManager.Instance.PlayTrack(MusicManager.Instance.GameOverMusic);
            }
            else
            {
                Debug.LogError("No se encontró el MusicManager en la escena.");
            }
            
            //EventSystem.current.gameObject.SetActive(false);
            //Debug.Log("event system desactivado");
        }
    }
}
