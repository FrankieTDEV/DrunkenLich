using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrinkBeer : MonoBehaviour
{
    private TkingDamage _tkingDamage;
    [SerializeField] private GameObject spawnUnit;
    [SerializeField] private GameObject spawnPoint;

    public bool canDrink = true;

    private void Start()
    {
        _tkingDamage = GetComponent<TkingDamage>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Collider2D col = GetComponent<Collider2D>();
            if (col.OverlapPoint(mousePos) && col.CompareTag("AllyTower"))
            {
                if (canDrink) Drink();
            }
        }
    }

    /*private void OnMouseDown()
    {
        if (canDrink) Drink();
    }*/

    private void Drink()
    {
            StartCoroutine(SpawnUnitsOnDrink(_tkingDamage.shield));
    }

    private IEnumerator SpawnUnitsOnDrink(int shield)
    {
        canDrink = false;
        int drain = 0;
        if (shield > 0 && shield <= 25)
        {
            drain = 0;
        }
        else if (shield > 25 && shield <= 50)
        {
            drain = 25;
        }
        else if (shield > 50 && shield <= 75)
        {
            drain = 50;
        }
        else if (shield > 75)
        {
            drain = 75;
        }

        for (int i = shield; i > drain; i--)
            {
            _tkingDamage.shield--;
                Instantiate(spawnUnit, spawnPoint.transform.position, Quaternion.identity);
                yield return new WaitForSeconds(Random.Range(0.1f, 1));
            }

        yield return null;

        canDrink = true;
    }
}
