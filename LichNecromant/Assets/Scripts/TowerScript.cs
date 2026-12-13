using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TowerScript : MonoBehaviour
{
    
    [SerializeField] private GameObject bubble;
    [SerializeField] private GameObject gorlishko;
   

    [System.Serializable]
    public class Wave
    {
        public GameObject[] units;
        public int unitsCount;
        public int wavesTime;
    }



    [SerializeField] private Wave[] waves;
    private int CurrentWave = 0;

   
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
            InvokeRepeating("SpawnWaves", 1, waves[CurrentWave].wavesTime);
        }
       
    }
    private void SpawnBubble()
    {
        Vector2 bubblePos = new Vector2(gorlishko.transform.position.x + Random.Range(-0.1f, 0.1f), gorlishko.transform.position.y);
        Instantiate(bubble,bubblePos,transform.rotation);
    }


    private void SpawnWaves()
    {

    }
    
}
