using UnityEngine;
using System.Collections;
using UnityEngine.AI;

public class EnemyAnimationController : MonoBehaviour
{
    private Animator animator;
    private EnemyAttack enemyAttack;
    private EnemyMovement enemyMovement;
    private NavMeshAgent agent;
    private EnemyHealthSystem healthSystem;
    private DealDamage dealDamage;
    private SoundManager soundManager;
    private AudioSource audioSource;
    private PlayerHealthSystem playerHealthSystem;

    // Usamos hashes para mejorar el rendimiento
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int AttackSlash01Hash = Animator.StringToHash("AttackSlash01");
    private static readonly int AttackSlash02Hash = Animator.StringToHash("AttackSlash02");
    private static readonly int AttackStabHash = Animator.StringToHash("AttackStab");
    private static readonly int TakeDamageHash = Animator.StringToHash("TakeDamage");
    private static readonly int DieHash = Animator.StringToHash("Die");
    private static readonly int ScreamHash = Animator.StringToHash("Scream");
    private static readonly int ReviveHash = Animator.StringToHash("Revive");

    public PlayerHealthSystem PlayerHealthSystem
    {
        get => playerHealthSystem;
        set => playerHealthSystem = value;
    }

    public SoundManager SoundManager
    {
        get => soundManager;
        set => soundManager = value;
    }

    void Awake()
    {
        animator = GetComponent<Animator>();
        dealDamage = GetComponentInChildren<DealDamage>();
    }

    private void Start()
    {
        enemyAttack = GetComponent<EnemyAttack>();
        enemyMovement = GetComponent<EnemyMovement>();
        agent = GetComponent<NavMeshAgent>();
        healthSystem = GetComponent<EnemyHealthSystem>();
        audioSource = GetComponent<AudioSource>();
    }

    public void SetMovementSpeed(float speed)
    {
        animator.SetFloat(SpeedHash, speed);
    }

    
    public void PlayRevive()
        
    {
        if (healthSystem != null && healthSystem.isDead) return;
        animator.SetTrigger(ReviveHash);
    }
    
    public void PlaySlash01()
    {
        if (healthSystem != null && healthSystem.isDead) return;

        dealDamage.Damage = dealDamage.DefaultDamage;
        animator.SetTrigger(AttackSlash01Hash);
        EsperarParaAtacar(enemyAttack.cooldownAttack);
    }
    
    public void PlaySlash02()
    {
        if (healthSystem != null && healthSystem.isDead) return;
        
        dealDamage.Damage = (int) (dealDamage.DefaultDamage * 1.5);
        animator.SetTrigger(AttackSlash02Hash);
        EsperarParaAtacar(enemyAttack.cooldownAttack);
    }

    public void PlayStab()
    {
        if (healthSystem != null && healthSystem.isDead) return;
        
        dealDamage.Damage = dealDamage.DefaultDamage * 2;
        animator.SetTrigger(AttackStabHash);
        EsperarParaAtacar(enemyAttack.cooldownAttack);
    }

    public void PlayTakeDamage()
    {
        if (healthSystem != null && healthSystem.isDead) return;
        animator.SetTrigger(TakeDamageHash);
        EsperarParaAtacar(enemyAttack.cooldownHit);
    }

    public void PlayScream()
    {
        if (healthSystem != null && healthSystem.isDead) return;
        animator.SetTrigger(ScreamHash);
        if (!playerHealthSystem.IsDead)
        {
            audioSource.PlayOneShot(soundManager.screamSkeleton.clip);
        }
        EsperarParaAtacar(enemyAttack.cooldownHit);
    }

    public void StartDeath()
    {
        StopAllCoroutines();
        StartCoroutine(PlayDeath());
    }

    private IEnumerator PlayDeath()
    {
        animator.SetTrigger(DieHash);

        yield return new WaitForSeconds(3f);

        float duracion = 2f;
        float velocidad = 1.5f;
        float tiempoTranscurrido = 0;

        while (tiempoTranscurrido < duracion)
        {
            transform.Translate(Vector3.down * velocidad * Time.deltaTime);

            tiempoTranscurrido += Time.deltaTime;
            yield return null;
        }

        Destroy(gameObject);
    }

    IEnumerator EsperarParaAtacar(float cantidad) {
        enemyAttack.puedeAtacar = false;
    
        yield return new WaitForSeconds(cantidad);
    
        enemyAttack.puedeAtacar = true;
    }
    
    public void EnableDamage()
    {
        dealDamage.EnableDamage();
    }

    public void DisableDamage()
    {
        dealDamage.DisableDamage();
    }
}