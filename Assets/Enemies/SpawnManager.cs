using System;
using System.Collections;
using UnityEngine;
using Random = System.Random;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject[] spawnPoints;
    [SerializeField] private GameObject[] enemies;
    
    private int wavePoints;
    private int wavePointIncr;
    [SerializeField] private int wave;
    private int enemyType;
    private bool spawning;
    private int enemiesSpawned;
    private int enemiesDefeated;
    private GameObject player;
    [SerializeField] private PlayerHealthSystem playerHealthSystem;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private CoinsSystem coinsSystem;
    [SerializeField] private SoundManager soundManager;

    public int EnemiesDefeated
    {
        get => enemiesDefeated;
        set => enemiesDefeated = value;
    }

    public int Wave
    {
        get => wave;
        set => wave = value;
    }

    private void Start()
    {
        player = GameObject.FindWithTag("Player");
        wave = 1;
        wavePointIncr = 1;
        wavePoints = 1 + (wave - 1) * wavePointIncr;
        spawning = false;
        enemiesSpawned = 0;
    }

    void Update()
    {
        if (spawning == false && enemiesSpawned == enemiesDefeated)
        {
            StartCoroutine(SpawnWave(wavePoints));
        }
    }

    IEnumerator SpawnWave(int waveP)
    {
        spawning = true;
        enemiesDefeated = 0;
        enemiesSpawned = 0;
        
        yield return new WaitForSeconds(4f);
        
        playerHealthSystem.Health = playerHealthSystem.MaxHealth;
        
        uiManager.UpdateWaveText(wave);
        uiManager.ShowWaveText(true);
        
        for (int i = 0; i < wavePoints; i++)
        {
            SpawnEnemy(wave);
        }
        
        yield return new WaitForSeconds(4f);
        uiManager.ShowWaveText(false);
        
        // logica de spawn SpawnEnemy()
        // yield return new WaitForSeconds para delay entre spawns
        

        wave += 1;
        wavePoints += wavePointIncr;
        spawning = false;
    }

    void SpawnEnemy(int wave)
    {
        int spawnPos = UnityEngine.Random.Range(0, 4);

        if (wave == 1)
        {
            enemyType = 0;
        }
        else if (wave > 2)
        {
            int nRandom = UnityEngine.Random.Range(0, 4);
            if (nRandom == 3)
            {
                enemyType = 1;
            }
            else
            {
                enemyType = 0;
            }
        }
        
        GameObject enemigo = Instantiate(enemies[enemyType], spawnPoints[spawnPos].transform.position, Quaternion.identity);
        
        EnemyMovement enemyMovement = enemigo.GetComponent<EnemyMovement>();
        EnemyHealthSystem enemyHealthSystem = enemigo.GetComponent<EnemyHealthSystem>();
        DealDamage dealDamage = enemigo.GetComponentInChildren<DealDamage>();
        EnemyAnimationController enemyAnimationController = enemigo.GetComponent<EnemyAnimationController>();

        if (enemyType == 1)
        {
            dealDamage.Damage *= 2;
        }
        
        enemyMovement.objetivo = player.transform;
        enemyHealthSystem.SpawnManager = this;
        enemyHealthSystem.CoinSystem = coinsSystem;
        enemyHealthSystem.OSoundManager = soundManager;
        enemyAnimationController.SoundManager = soundManager;
        enemyAnimationController.PlayerHealthSystem = playerHealthSystem;
        
        dealDamage.PlayerHealthSystem = playerHealthSystem;
        enemiesSpawned += 1;
    }
}
