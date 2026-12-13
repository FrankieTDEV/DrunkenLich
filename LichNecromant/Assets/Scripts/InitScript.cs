using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class InitScript: MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private AudioSource aS; 
    private CameraMovement camMove => Camera.main.GetComponent<CameraMovement>();
    [SerializeField] private TMP_Text timerText;
    private float timer = 0f;
    TowerScript tw;

    private void Awake()
    {
        Time.timeScale = 0f;
        Invoke("ActivateRageMode", 120f);
        aS = GameObject.Find("Sound").GetComponent<AudioSource>();
        tw = GameObject.Find("EnemyBase").GetComponent<TowerScript>();
    }

    public void OnClick()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
        camMove.canMove = true;
        aS.Play();

    }

    private void Update()
    {
        timer += Time.deltaTime;
        int minutes = Mathf.FloorToInt(timer / 60f);
        int seconds = Mathf.FloorToInt(timer % 60f);
        timerText.text = ($"{minutes} : {seconds}");
    }

    private void ActivateRageMode()
    {
        tw.SetCoolDown(2f);
    }
}
