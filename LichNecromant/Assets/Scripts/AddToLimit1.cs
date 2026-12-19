using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddToLimit : MonoBehaviour
{
    [SerializeField] private ThrowrLimit _throwrLimit;
    private void Awake()
    {
        _throwrLimit = GameObject.Find("EnemyBase").GetComponent<ThrowrLimit>();
        _throwrLimit.throwerCount++;
    }

    private void OnDestroy()
    {
        _throwrLimit.throwerCount--;
    }
}
