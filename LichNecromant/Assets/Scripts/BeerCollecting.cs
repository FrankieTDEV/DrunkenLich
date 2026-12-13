using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BeerCollecting : MonoBehaviour
{

    private Animator _animator;
    private PudleScript _pudleScript;

    private UnitScript _unitScript;
    public int BeerHeld = 0;

    private void Awake()
    {
        BeerHeld = 0;
    }

    private void Start()
    {
        _animator = GetComponent<Animator>();
        _unitScript = GetComponent<UnitScript>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("BeerPuddle"));
        {
            _animator.SetBool("isAttacking", true);
            _pudleScript = collision.gameObject.GetComponent<PudleScript>();
            _unitScript.canMove = false;
            if (BeerHeld <= 24) InvokeRepeating(nameof(CollectBeer), 0.1f, 0.1f);
        }
    }
   /* private void OnTriggerEnter2D(Collision2D collision)
    {
        
    } */

    private void CollectBeer()
    {
        if(BeerHeld <= 24) BeerHeld++;
        else Invoke(nameof(EnableMovement),0f);
    }

    private void EnableMovement()
    {
        _animator.SetBool("isAttacking", false);
        _unitScript.canMove = true;
        _unitScript.ChangeDirection();
        if(_pudleScript != null) _pudleScript.GetMessage();
    }
}
