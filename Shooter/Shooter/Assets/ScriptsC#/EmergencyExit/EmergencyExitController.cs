using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/*

    Данный компонент отвечает за активацию запасных выходов
 
*/
public class EmergencyExitController : MonoBehaviour
{
    [SerializeField] private GameObject[] arrFances = new GameObject[2];

    [SerializeField] private RectTransform blockHeal;
    [SerializeField] private RectTransform blockProtection;

    [SerializeField] private Text healT;
    [SerializeField] private Text protectionT;

    public static bool detected = false;
    public static int fee = 100;


    // 
    private void Update()
    {
        if (detected)
        {
            PassageFee();
            detected = false;
        }
    }

    // Плата за проход
    public void PassageFee()
    {
        if (DataPlayer.money >= fee)
        {
            PlayerController.Message("-" + fee + "₽");
            DataPlayer.money -= fee;
        }
        else if (DataPlayer.currentProtection > 0)
        {
            PlayerController.Message("-" + fee + " брони!");
            PlayerController.DamagePlayer(ref DataPlayer.currentProtection, DataPlayer.totalProtection, protectionT, blockProtection, fee);
        }
        else if (DataPlayer.currentProtection <= 0)
        {
            PlayerController.Message("-" + fee + " здоровья!");
            PlayerController.DamagePlayer(ref DataPlayer.currentHealth, DataPlayer.totalHealth, healT, blockHeal, fee);
        }
    }
}
