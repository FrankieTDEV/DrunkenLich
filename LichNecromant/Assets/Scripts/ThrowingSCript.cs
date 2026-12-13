using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrowingSCript : MonoBehaviour
{
    private UnitScript _unitScript;

    private int targetsInRange;

    [SerializeField] private GameObject muzzle;
    [SerializeField] private GameObject projectile;

    private void Start()
    {
        _unitScript = GetComponent<UnitScript>();
        InvokeRepeating(nameof(Throw), 3, 3);
    }

    public void Throw()
    {
        if(targetsInRange <= 0) return;
        
           _unitScript.canMove = false;
        Instantiate(projectile, muzzle.transform.position, Quaternion.identity);
        Invoke(nameof(EnableMovement), 2); 
        
        
    }

    private void EnableMovement()
    {
        _unitScript.canMove = true;
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.gameObject.CompareTag("Ally") || col.gameObject.CompareTag("Enemy"))    targetsInRange++;
    }

    private void OnTriggerExit2D(Collider2D col)
    {
         if(col.gameObject.CompareTag("Ally") || col.gameObject.CompareTag("Enemy")) targetsInRange--;
     
    }

}
