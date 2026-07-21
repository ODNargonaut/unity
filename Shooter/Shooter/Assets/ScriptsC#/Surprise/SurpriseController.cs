using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/*

    Данный компонент отвечает за активацию надгробий
 
*/
public class SurpriseController : MonoBehaviour
{
    public GameObject[] arrSurprises = new GameObject[17];

    [SerializeField] private RectTransform blockHeal;
    [SerializeField] private RectTransform blockProtection;

    [SerializeField] private Text healT;
    [SerializeField] private Text protectionT;

    private int oneTime = 1;  // инициализировать всего одни раз

    public static int GodsWrath = -1;


    // 
    private void Update()
    {
        if (!MenuController.menuOpnOrCls && WaveMainController.actvWave) // Будут активироваться всегда в начале волны!
        {
            if (oneTime > 0)
            {
                for (int i = 0; i < arrSurprises.Length; i++)
                {
                    arrSurprises[i].SetActive(true);
                    arrSurprises[i].GetComponent<Surprise>().active = true;
                    arrSurprises[i].GetComponent<Surprise>().currentHealth = arrSurprises[i].GetComponent<Surprise>().totalHealth;
                }
                oneTime = 0;
            }

            if (GodsWrath > 0)
            {
                DamageSurprise();
                GodsWrath = -1;
            }
        }
        else if (!MenuController.menuOpnOrCls && !WaveMainController.actvWave) ByDefault();
    }

    // 
    public void DamageSurprise()
    {
        if (DataPlayer.currentProtection > 0)
        {
            PlayerController.Message("-" + GodsWrath + " брони!");
            PlayerController.DamagePlayer(ref DataPlayer.currentProtection, DataPlayer.totalProtection, protectionT, blockProtection, GodsWrath);
        }
        else if (DataPlayer.currentProtection <= 0)
        {
            PlayerController.Message("-" + GodsWrath + " здоровья!");
            PlayerController.DamagePlayer(ref DataPlayer.currentHealth, DataPlayer.totalHealth, healT, blockHeal, GodsWrath);
        }
    }

    // 
    public void ByDefault()
    {
        if (!PlayerController.gameOver || !WaveMainController.actvWave)
        {
            for (int i = 0; i < arrSurprises.Length; i++)
            {
                arrSurprises[i].SetActive(false);
            }
            oneTime = 1;
        }
    }
}
