using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerScript : MonoBehaviour
{
    
    [SerializeField] private GameObject bubble;
    [SerializeField] private GameObject gorlishko;


    private void Start()
    {
        InvokeRepeating("SpawnBubble",1,Random.Range(0.5f,2));
    }
    private void SpawnBubble()
    {
        Vector2 bubblePos = new Vector2(gorlishko.transform.position.x + Random.Range(-0.1f, 0.1f), gorlishko.transform.position.y);
        Instantiate(bubble,bubblePos,transform.rotation);
    }

    
}
