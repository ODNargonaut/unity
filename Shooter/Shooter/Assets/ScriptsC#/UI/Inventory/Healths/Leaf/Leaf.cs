using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/*

    Данный компонент хранит инфу об листе
     
*/
public class Leaf : MonoBehaviour, Healths
{
    public static int leaf = 0;

    public int Item { get { return leaf; } set { leaf = value; } }


             /* Данные лечения */
    public static int id = 302;
    public static int heal = 75;
    public static int money = 115;

    public int    ID { get { return id; } }
    public int  Heal { get { return heal; } }
    public int Money { get { return money; } set { money = value; } }


    // 
    public void Add()
    {
        leaf++;
    }

    // Для объектов-сюрпризов
    public static void SurpriseAdd()
    {
        int n = 1;
        leaf += n;
        PlayerController.Message("+" + n + " штука подорожника!");
    }

    // 
    public void ByDefault()
    {
        leaf = 0;
    }
}