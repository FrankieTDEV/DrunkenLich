using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileBehavior : MonoBehaviour
{
    [SerializeField]private int throwForce;
    

    [SerializeField] private int whoAmI = 1;

    private int damage = 2;

    private Rigidbody2D _rb;
    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();

        _rb.AddForce(new Vector2(throwForce * whoAmI, throwForce/2), ForceMode2D.Impulse);

        Destroy(gameObject, 5f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject collidedWith = collision.gameObject;
        TkingDamage _tkingDamage;
        _tkingDamage = collidedWith.GetComponent<TkingDamage>();
        //if(collidedWith.gameObject.CompareTag("EnemyTower") && whoAmI == 1)
        //{
        if(_tkingDamage != null)
        {
            _tkingDamage.TakeDamage(damage, transform.position);
            Destroy(gameObject);
        }
            
        //}
        //else Destroy(gameObject);
    }
}
