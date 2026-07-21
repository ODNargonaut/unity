using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/*
    
    Данный компонент отвевает за регулировку звука в игре
    
*/
public class Sound : MonoBehaviour
{
    // 
    public void ClickSound()
    {
        SoundController.ActvSound("clickSound");
    }

    // 
    public void ResetSound()
    {
        SoundController.ActvSound("reset");
    }
}
