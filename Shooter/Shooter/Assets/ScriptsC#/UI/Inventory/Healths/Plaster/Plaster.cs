using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/*

    Данный компонент хранит инфу об пластере
     
*/
public class Plaster : MonoBehaviour, Healths
{
    public static int plaster = 5;

    public int Item { get { return plaster; } set { plaster = value; } }


             /* Данные лечения */
    public static int id = 301;
    public static int heal = 25;
    public static int money = 59;

    public int    ID { get { return id; } }
    public int  Heal { get { return heal; } }
    public int Money { get { return money; } set { money = value; } }


    // 
    public void Add()
    {
        plaster++;
    }

    // Для объектов-сюрпризов
    public static void SurpriseAdd()
    {
        int n = 1;
        plaster += n;
        PlayerController.Message("+" + n + " штука пластеря!");
    }

    // 
    public void ByDefault()
    {
        plaster = 5;
    }
}