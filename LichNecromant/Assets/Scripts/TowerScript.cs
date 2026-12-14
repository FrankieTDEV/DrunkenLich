
using System.Collections;
using System.Collections.Generic;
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
            InvokeRepeating("SpawnBubble", 1, Random.Range(1.5f, 5f));
        }
        /*else if (gameObject.layer == enemyTower)
        {
            if (waves.Length > 0)
            {
                InvokeRepeating("SpawnWaves", 1, waves[CurrentWave].wavesTime);
            }
        }*/
    }

    private void SpawnBubble()
    {
        Vector2 bubblePos = new Vector2(
            gorlishko.transform.position.x + Random.Range(-0.1f, 0.1f),
            gorlishko.transform.position.y
        );

        Instantiate(bubble, bubblePos, transform.rotation);
    }

    private void SpawnWaves()
    {
        if (waves.Length == 0)
            return;

        Wave currentWave = waves[CurrentWave];

        if (currentWave.units == null || currentWave.units.Length == 0)
            return;

        for (int i = 0; i < currentWave.unitsCount; i++)
        {
            GameObject randomUnit = currentWave.units[
                Random.Range(0, currentWave.units.Length)
            ];

            Instantiate(
                randomUnit,
                gorlishko.transform.position,
                transform.rotation
            );
        }

        CurrentWave++;

        if (CurrentWave >= waves.Length)
        {
            CurrentWave = 0;
        }
    }


    public void SetCoolDown(float newCoolDown)
    {
        CancelInvoke("SpawnWaves");
        InvokeRepeating("SpawnWaves", newCoolDown, newCoolDown);
    }
}
