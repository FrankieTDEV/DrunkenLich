using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GiveBuff : MonoBehaviour
{
    private DrinkBeer _drinkBeer;

    private void Start()
    {
        _drinkBeer = GameObject.Find("HomeBase").GetComponent<DrinkBeer>();
    }

    private void Givaway()
    {
        for (int i = 0; i <= 7; i++)
        {
            if (_drinkBeer.buffIndex[i] == 1)
            {
                if (_drinkBeer.buffIndex[i+1] == 3)
                {
                    if (_drinkBeer.buffIndex[i+1] == 6)
                    {

                    }
                }
            }
        }
    }
}
