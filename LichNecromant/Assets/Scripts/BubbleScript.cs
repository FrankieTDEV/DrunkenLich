using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BubbleScript : MonoBehaviour
{
    private float difference;

    private FaceAnimScript _faceAnimScript;
    private Animator _animator;
    private Rigidbody2D rb2d;
    private float lifeSpan;
    private float age = 0;
    private SpriteRenderer sp;
    [SerializeField] private GameObject[] Ally = new GameObject[3];
     private GameObject spawnPoint;

    private void Start()
    {   
        _faceAnimScript = GameObject.Find("Litch").GetComponent<FaceAnimScript>();
        _animator = GetComponent<Animator>();  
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
        Instantiate(Ally[0], spawnPoint.transform.position, Quaternion.identity);
        Destroy(gameObject);
        _faceAnimScript.StartCoroutine(nameof(_faceAnimScript.Spawning));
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
            Collider2D col = GetComponent<Collider2D>();
            if(col.OverlapPoint(mousePos) && col.CompareTag("Bubble")) Pop();
        }

        if (difference >= 0.5 && difference <= 0.6)
        {
            _animator.SetBool("Upgarde", true);
            Invoke(nameof(Idle), 1);
        }

        if (difference >= 0.75 && difference <= 0.86)
        {
            _animator.SetBool("Upgarde", true);
            Invoke(nameof(Idle), 1);
        }
    }

    private void Idle()
    {
        _animator.SetBool("Upgarde", false);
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
        _faceAnimScript.StartCoroutine(nameof(_faceAnimScript.Spawning));
    }
}
