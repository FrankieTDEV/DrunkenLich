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
    private DrinkBeer _drinkBeer;
    private SpriteRenderer _spriteRenderer;
    private TkingDamage _tkingDamage;
    private Rigidbody2D _rb;

    [Header("stats")]
    [SerializeField] private int damage = 5; //�.3 = 0, �.2 = 2, �.1 = 5
    [SerializeField] private float speed;

    private void Start()
    {
        _drinkBeer = GameObject.Find("HomeBase").GetComponent<DrinkBeer>();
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

    public void TakeBuffAlly()
    {
        if (gameObject.CompareTag("Ally"))
        {
            if (_drinkBeer.buffIndex[1] == 3)
            {
                if (_drinkBeer.buffIndex[2] == 6)
                {
                    damage *= (int)1.5f;
                }
                else damage *= 2;
            }
            else if (_drinkBeer.buffIndex[1] == 4)
            {
                if (_drinkBeer.buffIndex[2] == 6)
                {
                    speed *= 1.5f;
                }
                else speed *= 2;
            }
            else if (_drinkBeer.buffIndex[1] == 5)
            {
                if (_drinkBeer.buffIndex[2] == 6)
                {
                    _tkingDamage.hp *= (int)1.5f;
                }
                else _tkingDamage.hp *= 2;
            }
        }
    }

    public void TakeBuffEnemy()
    {
        if (gameObject.CompareTag("Enemy"))
        {
            if (_drinkBeer.buffIndex[1] == 3)
            {
                if (_drinkBeer.buffIndex[2] == 6)
                {
                    damage = Mathf.RoundToInt(damage * 1.5f);
                }
                else damage *= 2;
            }
            else if (_drinkBeer.buffIndex[1] == 4)
            {
                if (_drinkBeer.buffIndex[2] == 6)
                {
                    speed *= 1.5f;
                }
                else speed *= 2;
            }
            else if (_drinkBeer.buffIndex[1] == 5)
            {
                if (_drinkBeer.buffIndex[2] == 6)
                {
                    _tkingDamage.hp = Mathf.RoundToInt(_tkingDamage.hp * 1.5f);
                }
                else _tkingDamage.hp *= 2;
            }
        }
    }
}
