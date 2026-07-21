using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/*

    Данный компонент хранит инфу об щите плюс
     
*/
public class ShieldPlus : MonoBehaviour, Protections
{
    public static int shieldPlus = 0;

    public int Item { get { return shieldPlus; } set { shieldPlus = value; } }


             /* Данные брони */
    public static int id = 403;
    public static int protection = 350;
    public static int money = 450;

    public int         ID { get { return id; } }
    public int Protection { get { return protection; } }
    public int      Money { get { return money; } set { money = value; } }


    // 
    public void Add()
    {
        shieldPlus++;
    }

    // Для объектов-сюрпризов
    public static void SurpriseAdd()
    {
        int n = 1;
        shieldPlus += n;
        PlayerController.Message("+" + n + " штука щита-плюс!");
    }

    // 
    public void ByDefault()
    {
        shieldPlus = 0;
    }
}