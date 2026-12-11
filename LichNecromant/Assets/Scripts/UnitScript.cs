using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class unitScript : MonoBehaviour
{
    [Header("func's")]
    public bool canMove = true;
    [SerializeField] private int direction = 1;

    [Header("links")]
    private TkingDamage _tkingDamage;
    private Rigidbody2D _rb;

    [Header("stats")]
    [SerializeField] private int damage = 5; //ñ.3 = 0, ñ.2 = 2, ñ.1 = 5
    [SerializeField] private float speed = 5;

    private void Start()
    {
        _tkingDamage = GetComponent<TkingDamage>();
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        _rb.velocity = new Vector2(speed * direction, transform.position.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject collided = collision.gameObject;

        if(collision.gameObject.CompareTag("Enemy"))
        {
            _tkingDamage.TakeDamage(damage);
        }
    }
}
