using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateEnemiesFromPortal : MonoBehaviour
{
 
    /*
    [SerializeField]
    private bool isWaveGo = true;
    private bool InstantiateGo;
    private bool SubSequentEnemy = true;


    [SerializeField]
    private GameObject _enemy;
    
    private GameObject ListOfenemies;
    static float interrupted_time = 10;
    static int minEnemies = 2;
    static int maxEnemies = 6;

    static float pingOSpawn = 0.5f;

    private int random;
    private int StepCounter;

    void Start()
    {
        ListOfenemies = GameObject.FindGameObjectWithTag("Container");

        
    }
    void Update()
    {
        if (isWaveGo)//Start Wave
        {
            StartCoroutine(DelaySpawnEnemies());
            random = UnityEngine.Random.Range(minEnemies, maxEnemies);
            isWaveGo = false;
            InstantiateGo = false;
            StepCounter = 0;
        }
        else
            InstantiateGo = true;

        if (InstantiateGo && SubSequentEnemy && StepCounter <= random)//Start Instantiate enemies in the wave
        {
            StartCoroutine(CreateEnemies());
            SubSequentEnemy = false;
            StepCounter++;
        }
    }
    void AddEnemy()
    {
        GameObject enemy = Instantiate(_enemy, transform.position, Quaternion.identity);
        enemy.transform.SetParent(ListOfenemies.transform);
    }

    IEnumerator DelaySpawnEnemies()
    {
        yield return new WaitForSeconds(interrupted_time);
        isWaveGo = true;


    }
    IEnumerator CreateEnemies()
    {
        yield return new WaitForSeconds(pingOSpawn);
        AddEnemy();
        SubSequentEnemy = true;
    }
    public void ChangeValuesForSpawn(int minEn, int maxEn, int interrupt)
    {
        CreateEnemiesFromPortal.minEnemies = minEn;
        CreateEnemiesFromPortal.maxEnemies = maxEn;
        CreateEnemiesFromPortal.interrupted_time = interrupt;
    }
    */
}
