using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThrowingSCript : MonoBehaviour
{
    private UnitScript _unitScript;

    [SerializeField] private GameObject muzzle;
    [SerializeField] private GameObject projectile;

    private void Start()
    {
        _unitScript = GetComponent<UnitScript>();
        InvokeRepeating(nameof(Throw), 3, 3);
    }

    public void Throw()
    {
        _unitScript.canMove = false;
        Instantiate(projectile, muzzle.transform.position, Quaternion.identity);
        Invoke(nameof(EnableMovement), 2);
    }

    private void EnableMovement()
    {
        _unitScript.canMove = true;
    }
}
