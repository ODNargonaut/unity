using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/*

    Данный компонент хранит инфу об Мега броне
     
*/
public class MegaArmor : MonoBehaviour, Protections
{
    static public int megaArmor = 0;

    public int Item { get { return megaArmor; } set { megaArmor = value; } }


             /* Данные брони */
    public static int id = 402;
    public static int protection = 150;
    public static int money = 155;

    public int         ID { get { return id; } }
    public int Protection { get { return protection; } }
    public int      Money { get { return money; } set { money = value; } }


    // 
    public void Add()
    {
        megaArmor++;
    }

    // Для объектов-сюрпризов
    public static void SurpriseAdd()
    {
        int n = 1;
        megaArmor += n;
        PlayerController.Message("+" + n + " штука мега-брони!");
    }

    // 
    public void ByDefault()
    {
        megaArmor = 0;
    }
}