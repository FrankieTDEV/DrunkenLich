using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerScript : MonoBehaviour
{
    
    [SerializeField] private GameObject bubble;
    [SerializeField] private GameObject gorlishko;


    private void Start()
    {
        InvokeRepeating("SpawnBubble",1,Random.Range(1,3));
    }
    private void SpawnBubble()
    {
        Instantiate(bubble,gorlishko.transform.position,transform.rotation);
    }

    
}
