using UnityEngine;
using System.Collections;

public class Animaciones : MonoBehaviour, IInfo
{
    private RaycastHit raycastHit;
    public Player_combat combatScript;
    private Animator animator;
    private InputSystem_Actions inputActions;
    [SerializeField] private WandAttack wandAttack;
    [SerializeField] private UIManager uiManager;
    private AudioSource audioSource;
    [SerializeField] private SoundManager soundManager;
    
    private float smoothTime = 0.1f;
    private float currentMoveX;
    private float currentMoveY;
    private float velocityX; 
    private float velocityY;
    
    private static readonly int DieHash = Animator.StringToHash("Die");
    private static readonly int isDeadHash = Animator.StringToHash("isDead");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int isAttackingHash = Animator.StringToHash("isAttacking");
    private static readonly int SpeedYHash = Animator.StringToHash("SpeedY");
    private static readonly int SpeedXHash = Animator.StringToHash("SpeedX");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int MoveHash = Animator.StringToHash("Move");
    
    public void AE_StartDamage() 
    {
        if(combatScript != null) combatScript.EnableDamage();
    }

    public void AE_EndDamage() 
    {
        if(combatScript != null) combatScript.DisableDamage();
    }

    public void AE_PlayAttackMusic()
    {
        if(combatScript != null) combatScript.PlayCombatMusic();
    }
    
    private void Awake()
    {
        inputActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }
    
    public void Info_Impacte_Superficie(RaycastHit hitInfo)
    {
        raycastHit = hitInfo;
    }

    void Start()
    {
        animator = GetComponent<Animator>();
        combatScript = GetComponentInParent<Player_combat>();
        audioSource = GetComponentInParent<AudioSource>();
    }

    void Update()
    {
        Vector2 input = inputActions.Player.Move.ReadValue<Vector2>();
    
        float dynamicSmooth = smoothTime;

        if (Mathf.Sign(input.y) != Mathf.Sign(currentMoveY) && input.y != 0)
        {
            dynamicSmooth = smoothTime * 0.5f; 
        }
        
        currentMoveX = Mathf.SmoothDamp(currentMoveX, input.x, ref velocityX, dynamicSmooth);
        currentMoveY = Mathf.SmoothDamp(currentMoveY, input.y, ref velocityY, dynamicSmooth);

        bool isMoving = input.sqrMagnitude > 0.01f;
        animator.SetBool(MoveHash, isMoving);

        animator.SetFloat(SpeedXHash, currentMoveX);
        animator.SetFloat(SpeedYHash, currentMoveY);        

        if ( raycastHit.collider != null)
        {
            if (inputActions.Player.Jump.IsPressed())
            {
                animator.SetBool(JumpHash,true);
            }
            else
            {
                animator.SetBool(JumpHash, false);
            }
        }
    }
    
    Coroutine coroutine_tempo = null;
    IEnumerator Temporizador(float tiempo) {
        yield return new WaitForSeconds(tiempo);
        coroutine_tempo = null;
    }
    
    public void StartDeath()
    {
        animator.SetTrigger(DieHash);
    }

    public void IsDead()
    {
        animator.SetBool(isDeadHash, true);
    }

    public void AnimacionAtaque(float tiempo)
    {
        if (coroutine_tempo == null)
        {
            coroutine_tempo = StartCoroutine(Temporizador(tiempo));
            animator.SetTrigger(AttackHash);
            int n = Random.Range(0, 2);
            if (n == 0) audioSource.PlayOneShot(soundManager.Wand1.clip);
            else audioSource.PlayOneShot(soundManager.Wand2.clip);
        }
    }

    public void Atacar()
    {
        wandAttack.Disparar();
    }
}
