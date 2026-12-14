using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrinkBeer : MonoBehaviour
{
    int j = 0;
    private TkingDamage _tkingDamage;
    [SerializeField] private GameObject spawnUnit;
    [SerializeField] private GameObject spawnPoint;
    private Animator _animator;

    [SerializeField] private GameObject[] barrel; //0 - barrel/ 1 - sq 2 - sk/ 3 - damage 4 - speed 5 - health/ 6 - 1.5 7 - 2;
    public int[] buffIndex = new int[3];

    public bool canDrink = true;

    private void Start()
    {
        _animator = barrel[0].gameObject.GetComponent<Animator>();
        _tkingDamage = GetComponent<TkingDamage>();
    }

    private void Update()
    {
        Debug.Log(_animator.GetInteger("rolling"));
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
        StartCoroutine(Buff());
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

    private IEnumerator Buff()
    {
        j = 0;
        int i;

        if (barrel != null && barrel.Length > 0 && barrel[0] != null)
        {
            barrel[0].SetActive(true);
        }
        yield return new WaitForSeconds(0.5f);

        i = Random.Range(1, 3); 
        barrel[i].SetActive(true);
        buffIndex[j] = i;
        j++;
        if (_animator != null) _animator.SetInteger("rolling", 1);

        yield return new WaitForSeconds(0.5f);
        i = Random.Range(3, 6); 
        barrel[i].SetActive(true);
        buffIndex[j] = i;
        j++;
        if (_animator != null) _animator.SetInteger("rolling", 2);

        yield return new WaitForSeconds(0.5f);
        i = Random.Range(6, 8);
        barrel[i].SetActive(true);
        buffIndex[j] = i;
        j++;
        if (_animator != null) _animator.SetInteger("rolling", 3);

        yield return new WaitForSeconds(0.5f);
        for (int l = 0; l < barrel.Length; l++)
        {
            if (barrel[l] != null)
            {
                barrel[l].SetActive(false);
            }
        }
        if (_animator != null) _animator.SetInteger("rolling", 0);
        GameObject[] allies = GameObject.FindGameObjectsWithTag("Ally");
        foreach (GameObject ally in allies)
        {
            UnitScript unit = ally.GetComponent<UnitScript>();
            if (unit != null)
            {
                unit.TakeBuffAlly();
            }
        }

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            UnitScript unit = enemy.GetComponent<UnitScript>();
            if (unit != null)
            {
                unit.TakeBuffEnemy();
            }
        }
    }
}
