using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TkingDamage : MonoBehaviour
{
    public bool isTower;

    [SerializeField] private int hp = 15; //á.3 = 15, á.2 = 5, á.1 = 10

    public void TakeDamage(int damage)
    {
        if (isTower) hp -= damage * 2;
        else hp -= damage;
    }
}
