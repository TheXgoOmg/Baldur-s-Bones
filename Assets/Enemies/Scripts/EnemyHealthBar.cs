using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    private EnemyHealthSystem enemyHealthSystem;
    [SerializeField] private Image healthbarSprite;
    private Canvas _canvas;
    private float _target;
    private float _reduceSpeed = 1f;
    private Color _red;
    private Color _green;
    private Camera mainCamera;
    
    private int maxHealth;

    private void Start()
    {
        mainCamera =  Camera.main;
        enemyHealthSystem = GetComponentInParent<EnemyHealthSystem>();
        _canvas = gameObject.GetComponent<Canvas>();
        _red = new Color(219/255f,55/255f,55/255f,255/255f);
        _green = new Color(35/255f,197/255f,63/255f,255/255f);
        healthbarSprite.color = _green;
        maxHealth = enemyHealthSystem.MaxHealth;
        UpdateHealthbar(maxHealth, maxHealth);
    }

    public void UpdateHealthbar(int health, int maxHealth)
    {
        _target = (float) health / maxHealth;
    }

    void Update()
    {
        if (mainCamera != null)
        {
            transform.rotation = mainCamera.transform.rotation;
        }
        else
        {
            Debug.Log("No Camera");
        }
        if (_canvas is not null)
        {
            healthbarSprite.fillAmount = Mathf.MoveTowards(healthbarSprite.fillAmount, _target, _reduceSpeed * Time.deltaTime);
            healthbarSprite.color = Color.Lerp(healthbarSprite.color, Color.Lerp(_red, _green, healthbarSprite.fillAmount), _reduceSpeed * Time.deltaTime );
        }
    }
}
