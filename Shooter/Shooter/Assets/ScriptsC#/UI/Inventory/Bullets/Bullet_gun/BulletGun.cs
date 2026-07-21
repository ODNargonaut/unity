using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/*

    Данный компонент хранит инфу об патронах для пистолета
     
*/
public class BulletGun : MonoBehaviour, Bullets
{
             /* Данные патронов */
    public static int id = 22;
    public static int damage = 8;
    public static int bullet = 20;
    public static int clip = 4;
    public static int money = 28;

    public int     ID { get { return id; } }
    public int Damage { get { return damage; } }
    public int Bullet { get { return bullet; } }
    public int   Clip { get { return clip; } }
    public int  Money { get { return money; } set { money = value; } }


    // 
    public void Add()
    {
        Gun.clip += clip;
    }

    // Для объектов-сюрпризов
    public static void SurpriseAdd()
    {
        Gun.clip += clip;
        PlayerController.Message("+" + clip + " магазин для пистолета!");
    }

    // 
    public int CurrentBullets() { return Gun.bullet; }

    // 
    public int BulletsMax() { return Gun.bulletMax(); }

    // 
    public int CurrentClip() { return Gun.clip; }

    // 
    public int ClipMax() { return Gun.clipMax(); }
}