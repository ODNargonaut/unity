using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameOverController : MonoBehaviour
{
    [SerializeField] private GameObject GUI_gameOver;

    public static bool actvGUIGO = false;
    public static bool deactvGUIGO = false;


    private void Update()
    {
        if (actvGUIGO)
        {
            ActiveBlockGameOver();
            actvGUIGO = false;
        }

        if (deactvGUIGO)
        {
            DeactiveBlockGameOver();
            deactvGUIGO = false;
        }
    }

    // 
    private void ActiveBlockGameOver() { GUI_gameOver.SetActive(true); }

    // 
    private void DeactiveBlockGameOver() { GUI_gameOver.SetActive(false); }
}
