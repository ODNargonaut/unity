using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/*

    Данный компонент хранит инфу об патронах для снайперки
     
*/
public class BulletSniperRifle : MonoBehaviour, Bullets
{
             /* Данные патронов */
    public static int id = 11;
    public static int damage = 18;
    public static int bullet = 10;
    public static int clip = 2;
    public static int money = 65;

    public int     ID { get { return id; } }
    public int Damage { get { return damage; } }
    public int Bullet { get { return bullet; } }
    public int   Clip { get { return clip; } }
    public int  Money { get { return money; } set { money = value; } }


    // 
    public void Add()
    {
        SniperRifle.clip += clip;
    }

    // Для объектов-сюрпризов
    public static void SurpriseAdd()
    {
        SniperRifle.clip += clip;
        PlayerController.Message("+" + clip + " магазин для снайперки!");
    }

    // 
    public int CurrentBullets() { return SniperRifle.bullet; }

    // 
    public int BulletsMax() { return SniperRifle.bulletMax(); }

    // 
    public int CurrentClip() { return SniperRifle.clip; }

    // 
    public int ClipMax() { return SniperRifle.clipMax(); }
}
