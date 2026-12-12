using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GiveOutBeer : MonoBehaviour
{
    private BeerCollecting _beerCollecting;
    private TkingDamage _tkingDamage;

    private void Start()
    {
        _beerCollecting = GetComponent<BeerCollecting>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "spawnPointAlly" && _beerCollecting.BeerHeld > 0)
        {
            //_tkingDamage = collision.gameObject.GetComponent<TkingDamage>();

            _tkingDamage = GameObject.Find("HomeBase").GetComponent<TkingDamage>();

            _tkingDamage.shield += _beerCollecting.BeerHeld;

            if (_tkingDamage.shield > 100)
            {
                _tkingDamage.shield = 100;
            }
            Destroy(gameObject);
        }
    }
}
