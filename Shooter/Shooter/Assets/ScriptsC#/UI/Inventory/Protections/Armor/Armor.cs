using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/*

    Данный компонент хранит инфу об броне
     
*/
public class Armor : MonoBehaviour, Protections
{
    public static int armor = 5;

    public int Item { get { return armor; } set { armor = value; } }


             /* Данные брони */
    public static int id = 401;
    public static int protection = 30;
    public static int money = 50;
    
    public int         ID { get { return id; } }
    public int Protection { get { return protection; } }
    public int      Money { get { return money; } set { money = value; } }


    // 
    public void Add()
    {
        armor++;
    }

    // Для объектов-сюрпризов
    public static void SurpriseAdd()
    {
        int n = 1;
        armor += n;
        PlayerController.Message("+" + n + " штука брони!");
    }

    // 
    public void ByDefault()
    {
        armor = 5;
    }
}