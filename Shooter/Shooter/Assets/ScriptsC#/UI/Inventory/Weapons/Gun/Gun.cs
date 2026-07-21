using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/*

    Данный компонент хранит инфу об пистолете
     
*/
public class Gun : MonoBehaviour, Weapons
{
             /* Покупка товара */
    public static bool buy = true;

    public bool Buy { get { return buy; } set { buy = value; } }


             /* Улучшение товара */
    public static bool improve = true;
    public static int improveDamage = 4;
    public static int improveDistance = 5;
    public static float improveRecharge = 0.2f;
    public static int improveMoney = 40;

    public bool          Improve { get { return improve; }         set { improve = value; } }
    public int     ImproveDamage { get { return improveDamage; }   set { improveDamage = value; } }
    public int   ImproveDistance { get { return improveDistance; } set { improveDistance = value; } }
    public float ImproveRecharge { get { return improveRecharge; } set { improveRecharge = value; } }
    public int      ImproveMoney { get { return improveMoney; }    set { improveMoney = value; } }


             /* Данные орижия */
    public static int         id = 2;
    public static int     damage = 8;
    public static int     bullet = 20;
    public static float delayShot = 0.25f;
    public static bool numberBulletsAtTime = false;
    public static int       clip = 10;
    public static int   distance = 30;
    public static float recharge = 1.1f;
    public static int      money = 0;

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

        improveDamage += 2;
        // improveDistance += 2;
        // improveRecharge += 0.02f;
        improveMoney += 239;
    }

    // Махсимальное значение характеристик
    public static int     damageMax() { return 9999; }
    public static int     bulletMax() { return 99; }   // В разных оружиях максимум патронов отличается 
    public static int       clipMax() { return 999; }   // В разных оружиях максимум обойм отличается
    public static int   distanceMax() { return 999; }
    public static float rechargeMax() { return 0.0f; }
    public static int      moneyMax() { return 999999999; }

    // Текущее максимальное кол-во патронов
    public int currentMaxNumBullets() { return BulletGun.bullet; }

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
        buy = true;

        improve = true;
        improveDamage = 4;
        // improveDistance = 5;
        // improveRecharge = 0.2f;
        improveMoney = 40;

        id = 2;
        damage = 8;
        bullet = 20;
        numberBulletsAtTime = false;
        clip = 10;
        distance = 30;
        recharge = 1.1f;
        money = 0;
    }
}
