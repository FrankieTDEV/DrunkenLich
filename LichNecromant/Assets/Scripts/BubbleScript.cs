using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BubbleScript : MonoBehaviour
{
    private Rigidbody2D rb2d;
    private float lifeSpan;
    private float age = 0;
    private SpriteRenderer sp;
    [SerializeField] private GameObject Ally;
     private GameObject spawnPoint;

    private void Start()
    {   
        rb2d = GetComponent<Rigidbody2D>();
        sp = GetComponent<SpriteRenderer>();
        lifeSpan = Random.Range(1, 3);
        rb2d.gravityScale = (lifeSpan / 1.5f) * -1;
        spawnPoint = GameObject.Find("spawnPointAlly");
        Destroy(gameObject,lifeSpan);

        
    }

    private void Update()
    {
        age += Time.deltaTime;
        float color = age / lifeSpan;
         sp.color = new Color(color,255,255);
    }

    private void OnMouseDown()
    {
        Destroy(gameObject);
        if(spawnPoint != null)
        {
            Instantiate(Ally,spawnPoint.transform.position,transform.rotation);
        }

       
    }



}
