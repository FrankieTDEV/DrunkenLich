using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class unitScript : MonoBehaviour
{
    [Header("func's")]
    public bool canMove = true;

    private bool isAlly;

    [Header("links")]
    private Rigidbody2D _rb;

    [Header("stats")]
    [SerializeField] private float speed = 5;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();

        if(gameObject.CompareTag("Ally"))
        {
            isAlly = true;
        }
        else
        {
            isAlly = false;
        }
    }

    private void Update()
    {
        if(canMove && isAlly)
        {
            _rb.velocity = new Vector2(speed, transform.position.y);
        }
        else if(canMove && !isAlly)
        {
            _rb.velocity = new Vector2(-speed, transform.position.y);
        }
        
    }
}
