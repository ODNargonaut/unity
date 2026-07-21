using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/*

    Данный компонент хранит инфу об игроке
     
*/
public class DataPlayer : MonoBehaviour
{
             /* = Результаты ирока в игре = */
    public static string namePlayer = "ananimus";
    public static long xp = 0;
    public static long killZombie = 0;
    public static long time = 0;
    /* ============ = ============ */

    /* Позиция ирока на сцене */
    public static Vector3 posByDefault = new Vector3(74.7f, 0.0f, 76.71f);
    public static Vector3 currentPos = new Vector3();

    public static int damageWeapon = 0;

             /* Здоровие игрока */
    public static float currentHealth = 100.0f;
    public static float totalHealth = 100.0f;

             /* Броня игрока */
    public static float currentProtection = 100.0f;
    public static float totalProtection = 100.0f;

    /* Деньги игрока */
    public static long initialMoney = 500;
    public static long money = 0;


             /* Предметы исциления */
    public static int[] itemsHeal = {301, 302, 303};

             /* Предметы защиты */
    public static int[] itemsProtection = {401, 402, 403};

             /* Купленное оружие */
    public static int[] purchasedWeapons = new int[3];


    // 
    public static void ByDefault()
    {
        damageWeapon = 0;

        currentHealth = 100.0f;
        totalHealth = 100.0f;

        currentProtection = 100.0f;
        totalProtection = 100.0f;

        money = 0;

        purchasedWeapons = new int[3];

    }
}
