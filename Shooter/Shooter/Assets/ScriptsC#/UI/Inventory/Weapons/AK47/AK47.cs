using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/*

    Данный компонент хранит инфу об AK47
     
*/
public class AK47 : MonoBehaviour, Weapons
{
             /* Покупка товара */
    public static bool buy = false;

    public bool Buy { get { return buy; } set { buy = value; } }


             /* Улучшение товара */
    public static bool improve = true;
    public static int improveDamage = 6;
    public static int improveDistance = 7;
    public static float improveRecharge = 0.1f;
    public static int improveMoney = 90;

    public bool          Improve { get { return improve; }         set { improve = value; } }
    public int     ImproveDamage { get { return improveDamage; }   set { improveDamage = value; } }
    public int   ImproveDistance { get { return improveDistance; } set { improveDistance = value; } }
    public float ImproveRecharge { get { return improveRecharge; } set { improveRecharge = value; } }
    public int      ImproveMoney { get { return improveMoney; }    set { improveMoney = value; } }


             /* Данные орижия */
    public static int         id = 3;
    public static int     damage = 12;
    public static int     bullet = 40;
    public static float delayShot = 0.15f;
    public static bool numberBulletsAtTime = true;
    public static int       clip = 7;
    public static int   distance = 63;
    public static float recharge = 1.6f;
    public static int      money = 48000;

    public int         ID { get { return id; } }
    public int     Damage { get { return damage; }   set {   damage = value; } }
    public int     Bullet { get { return bullet; }   set {   bullet = value; } }
    public int       Clip { get { return clip; }     set {     clip = value; } }
    public int   Distance { get { return distance; } set { distance = value; } }
    public float Recharge { get { return recharge; } set { recharge = value; } }
    public int      Money { get { return money; }    set {    money = value; } }

             /* Кол-во пуль за выстрел */
    public bool numBulletsAtTime { get { return numberBulletsAtTime; } set { numberBulletsAtTime = value; } }

             /* Задержка между выстрелами */
    public float delayBetweenShots { get { return delayShot; } set { delayShot = value; } }

    // 
    public void ImproveMethod()
    {
        damage += improveDamage;
        // distance += improveDistance;
        // recharge -= improveRecharge;

        improveDamage += 3;
        // improveDistance += 3;
        // improveRecharge += 0.02f;
        improveMoney += 355;
    }

    // Махсимальное значение характеристик
    public static int     damageMax() { return 9999; }
    public static int     bulletMax() { return 999; }   // В разных оружиях максимум патронов отличается 
    public static int       clipMax() { return 99; }    // В разных оружиях максимум обойм отличается
    public static int   distanceMax() { return 999; }
    public static float rechargeMax() { return 0.0f; }
    public static int      moneyMax() { return 999999999; }

    // Текущее максимальное кол-во патронов
    public int currentMaxNumBullets() { return BulletAK47.bullet; }

    // 
    public bool CheckMax()
    {
        if (damage >= damageMax()) return true;
        if (distance >= distanceMax()) return true;
        if (recharge <= rechargeMax()) return true;
        return false;
    }

    // 
    public void ByDefault()
    {
        buy = false;

        improve = true;
        improveDamage = 6;
        // improveDistance = 7;
        // improveRecharge = 0.1f;
        improveMoney = 90;

        id = 3;
        damage = 12;
        bullet = 40;
        numberBulletsAtTime = true;
        clip = 7;
        distance = 63;
        recharge = 1.6f;
        money = 48000;
    }
}
