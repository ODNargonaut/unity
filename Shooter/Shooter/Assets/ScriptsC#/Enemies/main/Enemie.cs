using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;


/*

    = Это главный компонент у всех врагов! =
     
*/
public class Enemie : MonoBehaviour
{
    // Реакция на удар
    public void ReactToHit()
    {
        Enemie01 enemy = GetComponent<Enemie01>();
        enemy.heal -= DataPlayer.damageWeapon;

        PlayerController.Message("+" + Enemie01.rewardMoney + "₽");

        DataPlayer.money += Enemie01.rewardMoney;
        DataPlayer.xp    += Enemie01.rewardXP;

        if (enemy.active && enemy.heal <= 0)
        {
            enemy.GetComponent<NavMeshAgent>().enabled = false;

            GetComponent<Enemie01>().active = false;
            StartCoroutine(Die());
        }
    }

    // 
    private IEnumerator Die()
    {
        //transform.Rotate(-90, 0, 0);
        //transform.position = new Vector3(transform.position.x, 1, transform.position.z);
        yield return new WaitForSeconds(0.0f);
        EnemyController.currentAimKillZombie--;
        // Debug.Log("Kill_Zombie: " + EnemyController.currentAimKillZombie + "/" + EnemyController.totalAimKillZombieByDefault);
        DataPlayer.killZombie++;
        Destroy(this.gameObject);
    }
}
