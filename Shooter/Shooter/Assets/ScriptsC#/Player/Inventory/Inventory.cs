using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/*

    Данный компонетн отвечает за открытие или закрытие инвенторя игрока
     
*/
public class Inventory : MonoBehaviour
{
    [SerializeField] GameObject inventoryPlayer;
    
    public static bool inventoryOpenOrClose = false;  // отслеживаем открыт ли инвентарь

    
    // 
    private void Start()
    {
        inventoryPlayer.SetActive(false);
    }

    // 
    private void Update()
    {
        if (!Input.GetMouseButton(0) && !Input.GetMouseButton(1) && !MenuController.menuOpnOrCls && !PlayerController.gameOver)
        {
            if (Input.GetKeyDown(KeyCode.Tab) && !inventoryOpenOrClose && !WaveMainController.showBlockWave)
            {
                SoundController.ActvSound("opn/cls");

                OpenInventor();
                inventoryOpenOrClose = true;

                GetComponent<MouseLook>().inventOpnOrCls = true;
                FindObjectOfType<MouseLook>().enabled = false;
            }
            else if ( (Input.GetKeyDown(KeyCode.Tab) || WaveMainController.showBlockWave) && inventoryOpenOrClose)
            {
                SoundController.ActvSound("opn/cls");

                CloseInventor();
                inventoryOpenOrClose = false;

                FindObjectOfType<MouseLook>().enabled = true;
                GetComponent<MouseLook>().inventOpnOrCls = false;
            }
        }
    }

    // 
    public void OpenInventor()
    {
        inventoryPlayer.SetActive(true);
    }

    // 
    public void CloseInventor()
    {
        inventoryPlayer.SetActive(false);
    }
}
