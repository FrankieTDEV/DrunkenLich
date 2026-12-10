using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class unitScript : MonoBehaviour
{
    private float speed = 5;
    private GameObject enemyBase;

    private void Start()
    {
        if(gameObject.CompareTag("Ally"))
        {
            enemyBase = GameObject.Find("EnemyBase");
        }
        else
        {
            enemyBase = GameObject.Find("HomeBase");
        }
    }

    private void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, enemyBase.transform.position, speed * Time.deltaTime);
    }
}
