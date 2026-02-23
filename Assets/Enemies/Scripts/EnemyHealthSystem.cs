using UnityEngine;

public class EnemyHealthSystem : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth;
    private EnemyHealthBar healthBar;
    private int health;
    public EnemyAnimationController animator;
    public bool isDead = false;
    private BoxCollider boxCollider;
    private Canvas canvas;
    [SerializeField] private SpawnManager spawnManager;
    [SerializeField] private CoinsSystem coinSystem;
    private InfoEnemy infoEnemy;
    private SoundManager oSoundManager;
    private AudioSource audioSource;


    public SoundManager OSoundManager
    {
        set => oSoundManager = value;
    }

    public int MaxHealth
    {
        get => maxHealth;
    }

    public SpawnManager SpawnManager
    {
        set => spawnManager = value;
    }

    public CoinsSystem CoinSystem
    {
        set => coinSystem = value;
    }

    public void Start()
    {
        canvas = GetComponentInChildren<Canvas>();
        boxCollider = GetComponent<BoxCollider>();
        healthBar = GetComponentInChildren<EnemyHealthBar>();
        health = maxHealth;
        infoEnemy = gameObject.GetComponent<InfoEnemy>();
        audioSource = GetComponent<AudioSource>();
    }
    
    public void TakeDamage(int amount)
    {
        if (isDead) return;

        health -= amount;
        
        
        healthBar.UpdateHealthbar(health,maxHealth);
        
        if (health <= 0) 
        {
            Morir();
            audioSource.PlayOneShot(oSoundManager.enemyDeath.clip);
        } 
        else if (animator != null)
        {
            animator.PlayTakeDamage();
            audioSource.PlayOneShot(oSoundManager.hitEnemy.clip);
        }
    }

    private void Morir()
    {
        isDead = true;

        coinSystem.AddCoins(infoEnemy.BoneRewards);
        
        spawnManager.EnemiesDefeated += 1;
        
        gameObject.layer = LayerMask.NameToLayer("Ghost");
        boxCollider.enabled = false;
        
        // Desactivar el NavMeshAgent para que no choque con otros
        if (TryGetComponent<UnityEngine.AI.NavMeshAgent>(out var agent))
        {
            // Intentamos detenerlo si est� activo y en una malla v�lida
            if (agent.isActiveAndEnabled && agent.isOnNavMesh)
            {
                agent.isStopped = true;
            }
            agent.enabled = false;
        }

        if (animator != null) animator.StartDeath();

        // Desactivamos componentes de movimiento y ataque
        GetComponent<EnemyMovement>().enabled = false;
        if (TryGetComponent<EnemyAttack>(out var attack)) attack.enabled = false;
        
        canvas.enabled = false;
    }

    public void DesactivarCanvas()
    {
        canvas.enabled = false;
    }
}
