using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/*

    Данный компонент хранит инфу об Мега лечении
     
*/
public class MegaHeal : MonoBehaviour, Healths
{
    public static int megaHeal = 0;

    public int Item { get { return megaHeal; } set { megaHeal = value; } }


             /* Данные лечения */
    public static int id = 303;
    public static int heal = 650;
    public static int money = 660;

    public int    ID { get { return id; } }
    public int  Heal { get { return heal; } }
    public int Money { get { return money; } set { money = value; } }


    // 
    public void Add()
    {
        megaHeal++;
    }

    // Для объектов-сюрпризов
    public static void SurpriseAdd()
    {
        int n = 1;
        megaHeal += n;
        PlayerController.Message("+" + n + " штука пузырька!");
    }

    // 
    public void ByDefault()
    {
        megaHeal = 0;
    }
}