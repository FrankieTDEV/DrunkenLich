using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BubbleScript : MonoBehaviour
{
    private float difference;

    private Rigidbody2D rb2d;
    private float lifeSpan;
    private float age = 0;
    private SpriteRenderer sp;
    [SerializeField] private GameObject[] Ally = new GameObject[3];
     private GameObject spawnPoint;

    private void Start()
    {   
        rb2d = GetComponent<Rigidbody2D>();
        sp = GetComponent<SpriteRenderer>();
        lifeSpan = Random.Range(6, 8);
        rb2d.gravityScale = ((lifeSpan / 1.5f) - 3) * -1;
        spawnPoint = GameObject.Find("spawnPointAlly");
        Invoke(nameof(lifespanEnd), lifeSpan);
        //Destroy(gameObject,lifeSpan);
    }

    private void lifespanEnd()
    {
        Destroy(gameObject);
        Instantiate(Ally[0], spawnPoint.transform.position, Quaternion.Euler(0, 0, 0));
    }

    private void Update()
    {
        age += Time.deltaTime;
        difference = age / lifeSpan;
        float channel = 1f - difference;
        sp.color = new Color(channel, 1f, 1f);
        //sp.color = new Color(255 - difference*255, 255, 255);
        
        if(Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            if(GetComponent<Collider2D>().OverlapPoint(mousePos)) Pop();
        }
    }


    private void Pop()
    {
        Destroy(gameObject);
        if (spawnPoint != null)
        {
            if (difference >= 0 && difference < 0.51f) Instantiate(Ally[0], spawnPoint.transform.position, Quaternion.identity);
            else if (difference >= 0.51f && difference < 0.75f) Instantiate(Ally[1], spawnPoint.transform.position, Quaternion.identity);
            else if (difference >= 0.75f) Instantiate(Ally[2], spawnPoint.transform.position, Quaternion.identity);
        }
    }
}
