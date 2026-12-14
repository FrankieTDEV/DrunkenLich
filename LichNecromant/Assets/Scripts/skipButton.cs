using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class skipButton : MonoBehaviour
{
    [SerializeField] private CutsceneSoundScript _cutscene;

    public void Skip()
    {
        _cutscene.CutsceneEnd();
    }
}
