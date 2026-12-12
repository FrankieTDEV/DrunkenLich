using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PudleScript : MonoBehaviour
{
    private SpriteRenderer _sr;
    private float transparency = 0f;

    void Start()
    {
        _sr = GetComponent<SpriteRenderer>();
        InvokeRepeating(nameof(Appear), 0.1f, 0.1f);
    }

    void Update()
    {
        
    }

    private void Appear()
    {
        if (transparency <= 1)
        {
            transparency += 0.05f;
            _sr.color = new Color(1f, 1f, 1f, transparency);
        }
    }

    public void GetMessage()
    {
        InvokeRepeating(nameof(Disappear), 0.1f, 0.1f);
    }

    public void Disappear()
    {
        if (transparency >= 0)
        {
            transparency -= 0.05f;
            _sr.color = new Color(1f, 1f, 1f, transparency);
        }
        else Destroy(gameObject);
    }
}
