using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InitScript: MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private AudioSource aS => GameObject.Find("Sound").GetComponent<AudioSource>();
    private CameraMovement camMove => Camera.main.GetComponent<CameraMovement>();

    private void Awake()
    {
        Time.timeScale = 0f;
    }

    public void OnClick()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
        camMove.canMove = true;
        aS.Play();


    }
}
