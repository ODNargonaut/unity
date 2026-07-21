using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/*

    Данный компонент отвечает за запасные выходы в тупиках
 
*/
public class EmergencyExit : MonoBehaviour
{
    [SerializeField] private GameObject player;


    // 
    private void OnTriggerEnter(Collider other)
    {
        if (player.GetComponent<CharacterController>() && WaveMainController.actvWave)
        {
            EmergencyExitController.detected = true;
            SoundController.ActvSound("exit");
        }
    }
}
