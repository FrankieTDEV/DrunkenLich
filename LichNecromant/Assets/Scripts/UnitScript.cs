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
    private SpriteRenderer _spriteRenderer;
    private TkingDamage _tkingDamage;
    private Rigidbody2D _rb;

    [Header("stats")]
    [SerializeField] private int damage = 5; //�.3 = 0, �.2 = 2, �.1 = 5
    [SerializeField] private float speed;

    private void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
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
        int allyLayer = LayerMask.NameToLayer("Ally");
        int enemyLayer = LayerMask.NameToLayer("Enemy");
        int allyTower = LayerMask.NameToLayer("AllyTower");
        int enemyTower = LayerMask.NameToLayer("EnemyTower");


        int myLayer = gameObject.layer;
        int otherLayer = collided.layer;

        bool canAttack =
            (myLayer == allyLayer && (otherLayer == enemyLayer || otherLayer == enemyTower)) ||
            (myLayer == enemyLayer && (otherLayer == allyLayer || otherLayer == allyTower));

        if(canAttack)
        {

            TkingDamage enemyDamage = collided.GetComponent<TkingDamage>();

            if(enemyDamage != null && enemyDamage.isTower)
            {
                enemyDamage.TakeDamage(damage, transform.position);
                Destroy(gameObject);
            }
            else if (enemyDamage.gameObject.GetComponent<TkingDamage>() != null)
            {
                enemyDamage.TakeDamage(damage, transform.position);
            }
        }
    }

    public void ChangeDirection()
    {
        _spriteRenderer.flipX = true;
        direction = -1;
        speed = 5;
    }
}
