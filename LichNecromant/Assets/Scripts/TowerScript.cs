using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerScript : MonoBehaviour
{
    
    [SerializeField] private GameObject bubble;
    [SerializeField] private GameObject gorlishko;
    [SerializeField] private GameObject enemySpawnPoint;
   

    [System.Serializable]
    public class Wave
    {
        public GameObject[] units;
        public float spawnDelay;
    }
    [SerializeField] private Wave[] waves;


   
    private void Start()
    {
        int allyTower = LayerMask.NameToLayer("AllyTower");
        int enemyTower = LayerMask.NameToLayer("EnemyTower");

        if (gameObject.layer == allyTower)
        {
             InvokeRepeating("SpawnBubble",1,Random.Range(1.5f,5));
        }
        else if(gameObject.layer == enemyTower)
        {
            StartCoroutine(SpawnWaves());
        }
       
    }
    private void SpawnBubble()
    {
        Vector2 bubblePos = new Vector2(gorlishko.transform.position.x + Random.Range(-0.1f, 0.1f), gorlishko.transform.position.y);
        Instantiate(bubble,bubblePos,transform.rotation);
    }


    private IEnumerator SpawnWaves()
    {
       while(true)
        {
            Wave randomWave = waves[Random.Range(0,waves.Length)];


            foreach(GameObject unit in randomWave.units)
            {
                Instantiate(unit, enemySpawnPoint.transform.position, transform.rotation);

                yield return new WaitForSeconds(randomWave.spawnDelay);
            }

            yield return new WaitForSeconds(randomWave.spawnDelay);
        }
    }
    
}
