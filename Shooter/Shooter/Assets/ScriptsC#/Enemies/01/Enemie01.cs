using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;


/*

    Данный компонент используется только у врага под номером 01
     
*/
public class Enemie01 : MonoBehaviour
{
    public bool active = false;

    public int id = 0;

    public static int healthByDefault   = 100;
    public static float speedByDefault  = 3.5f;
    public static float damageByDefault = 2.0f;
    public static int throughByDefault  = 1;

             /* Награда за попадание */
    public static long rewardMoney = 2;
    public static long rewardXP = 1;

    public int heal = 0;
    public float speed = 0.0f;
    public static float damage = 0.0f;
    public static int through = 1;


    // 
    void Start ()
    {
        active = true;

        heal = healthByDefault;
        GetComponent<NavMeshAgent>().speed = speedByDefault;
        damage = damageByDefault;
        through = throughByDefault;
    }    
}
