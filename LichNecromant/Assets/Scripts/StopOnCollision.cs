using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StopOnCollision : MonoBehaviour
{
    private unitScript _unitScript;
    private void Awake()
    {
        _unitScript = GetComponent<unitScript>();
    }

    void Update()
    {

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Ally"))
        {
           // _unitScript.canMove = false;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        _unitScript.canMove = true;
    }
}
