using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/*

    Данный компонент хранит инфу об снайперски
     
*/
public class SniperRifle : MonoBehaviour, Weapons
{
             /* Покупка товара */
    public static bool buy = false;

    public bool Buy { get { return buy; } set { buy = value; } }


             /* Улучшение товара */
    public static bool          improve = true;
    public static int     improveDamage = 3;
    public static int   improveDistance = 2;
    public static float improveRecharge = 0.01f;
    public static int      improveMoney = 70;

    public bool          Improve { get { return improve; }         set { improve = value; } }
    public int     ImproveDamage { get { return improveDamage; }   set { improveDamage = value; } }
    public int   ImproveDistance { get { return improveDistance; } set { improveDistance = value; } }
    public float ImproveRecharge { get { return improveRecharge; } set { improveRecharge = value; } }
    public int      ImproveMoney { get { return improveMoney; }    set { improveMoney = value; } }


             /* Данные орижия */
    public static int         id = 1;
    public static int     damage = 18;
    public static int     bullet = 10;
    public static float delayShot = 2.5f;
    public static bool numberBulletsAtTime = false;
    public static int       clip = 4;
    public static int   distance = 38;
    public static float recharge = 2.3f;
    public static int      money = 210000;

    public int         ID { get { return id; } }
    public int      Damage{ get { return damage; }   set {   damage = value; } }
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

        improveDamage += 1;
        // improveDistance += 1;
        // improveRecharge += 0.02f;
        improveMoney += 442;
    }

    // Махсимальное значение характеристик
    public static int     damageMax() { return 9999; }
    public static int     bulletMax() { return 999; }  // В разных оружиях максимум патронов отличается 
    public static int       clipMax() { return 99; }  // В разных оружиях максимум обойм отличается
    public static int   distanceMax() { return 999; }
    public static float rechargeMax() { return 0.0f; }
    public static int      moneyMax() { return 999999999; }

    // Текущее максимальное кол-во патронов
    public int currentMaxNumBullets() { return BulletSniperRifle.bullet; }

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
        improveDamage = 3;
        // improveDistance = 2;
        // improveRecharge = 0.01f;
        improveMoney = 70;

        id = 1;
        damage = 18;
        bullet = 10;
        numberBulletsAtTime = false;
        clip = 4;
        distance = 38;
        recharge = 2.3f;
        money = 210000;
    }
}
