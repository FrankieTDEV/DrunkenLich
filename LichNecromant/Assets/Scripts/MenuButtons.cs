using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuButtons : MonoBehaviour
{
 [SerializeField] private bool isPlay;
  [SerializeField] private bool isExit;
   [SerializeField] private bool isCredits;
   [SerializeField] private bool isPanelExit;
   [SerializeField] private GameObject creditsPanel;
    [SerializeField] private bool isMenu;


   public void OnClick()
    {
        if (isPlay) SceneManager.LoadScene(2);
        else if (isExit) Application.Quit();
        else if (isCredits) creditsPanel.SetActive(true);
        else if (isPanelExit) creditsPanel.SetActive(false);
        else if (isMenu) SceneManager.LoadScene(0);
    }

}
