using System.Collections;
using UnityEngine;

public class EnemyWaver : MonoBehaviour
{
    private ThrowrLimit _throwrLimit;

    private float difficulty = 0;

    [SerializeField] private GameObject[] enemies;

    private int unitCount;

    [SerializeField] private GameObject spawnPoint;

    private int throwers;

    private void Start()
    {
        _throwrLimit = GetComponent<ThrowrLimit>();
        InvokeRepeating(nameof(StartWave), 0, 3);
    }

    private void Update()
    {
        Debug.Log(difficulty);
    }

    private void StartWave() 
    {
        int i = (int)difficulty;
        if (i > 2) i = 2;
        if (_throwrLimit.throwerCount < 4)
        {
            Instantiate(enemies[i], spawnPoint.transform.position, Quaternion.identity);
        }
        else if (i != 1)
        {
            Instantiate(enemies[i], spawnPoint.transform.position, Quaternion.identity);
        }
            switch (i)
            {
                case 0:
                    difficulty += Random.Range(0.2f, 0.5f);
                    break;
                case 1:
                    difficulty += Random.Range(0.5f, 1f);
                    break;
                case 2:
                    difficulty = 0;
                    break;
                default:
                    difficulty = 0;
                    break;
            }
    }
    //діфікалті - це айді ворога який заспавнится. При спавні білки звичайной діфікалті повишаєтся на 0.2 - 0.5, при спавні зровера на 0.5 - 1, при спавні бігающої білки діффікалті скидаєтся до 0;
}
