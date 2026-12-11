using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class UnitScript : MonoBehaviour
{
    [Header("func's")]
    public bool canMove = true;
    public int direction = 1;

    [Header("links")]
    private TkingDamage _tkingDamage;
    private Rigidbody2D _rb;

    [Header("stats")]
    [SerializeField] private int damage = 5; //�.3 = 0, �.2 = 2, �.1 = 5
    [SerializeField] private float speed;

    private void Start()
    {
        _tkingDamage = GetComponent<TkingDamage>();
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if(canMove)
        {
             _rb.velocity = new Vector2(speed * direction, _rb.velocity.y);
        }
       
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject collided = collision.gameObject;

        if(collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Ally"))
        {

            TkingDamage enemyDamage = collided.GetComponent<TkingDamage>();

            if(enemyDamage != null)
            {
                enemyDamage.TakeDamage(damage,transform.position);
            }
            _tkingDamage.KnockBack(collision.transform.position);


        }
    }
}
