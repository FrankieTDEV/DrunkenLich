using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddToLimit1 : MonoBehaviour
{
    [SerializeField] private ThrowrLimit _throwrLimit;
    private void Awake()
    {
        _throwrLimit.throwerCount++;
    }

    private void OnDestroy()
    {
        _throwrLimit.throwerCount--;
    }
}
