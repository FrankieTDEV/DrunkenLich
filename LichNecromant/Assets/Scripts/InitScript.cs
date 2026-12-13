using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InitScript: MonoBehaviour
{
    [SerializeField] private GameObject panel;

    private void Awake()
    {
        Time.timeScale = 0.1f;
    }

    public void OnClick()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;



    }
}
