using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class unitScript : MonoBehaviour
{
    [Header("func's")]
    public bool canMove;

    [Header("links")]
    private Rigidbody2D _rb;
    private GameObject enemyBase;

    [Header("stats")]
    [SerializeField] private float speed = 5;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();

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
        /*if (canMove)*/
        _rb.velocity = new Vector2(speed, transform.position.y);
    }
}
