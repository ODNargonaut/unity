using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/*

    Данный компонент хранит инфу об патронах для AK47
     
*/
public class BulletAK47 : MonoBehaviour, Bullets
{
             /* Данные патронов */
    public static int id = 33;
    public static int damage = 12;
    public static int bullet = 40;
    public static int clip = 3;
    public static int money = 54;

    public int     ID { get { return id; } }
    public int Damage { get { return damage; } }
    public int Bullet { get { return bullet; } }
    public int   Clip { get { return clip; } }
    public int  Money { get { return money; } set { money = value; } }


    // 
    public void Add()
    {
        AK47.clip += clip;
    }

    // Для объектов-сюрпризов
    public static void SurpriseAdd()
    {
        AK47.clip += clip;
        PlayerController.Message("+" + clip + " магазин для ak47cyber!");
    }

    // 
    public int CurrentBullets() { return AK47.bullet; }

    // 
    public int BulletsMax() { return AK47.bulletMax(); }

    // 
    public int CurrentClip() { return AK47.clip; }

    // 
    public int ClipMax() { return AK47.clipMax(); }
}