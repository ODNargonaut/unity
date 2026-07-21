using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

/*

    = Это главный компонент у всех врагов! =

    Данный компонент является ИИ NPS
     
*/
public class MovementEnemie : MonoBehaviour
{
    private Enemie01 enemy;
    public GameObject goal;

    public RectTransform blockHeal;
    public RectTransform blockProtection;

    public Text healT;
    public Text protectionT;


    private int fps = 0;
    private int delay = 49;


    // 
    void Start ()
    {
        enemy = GetComponent<Enemie01>();
    }
	
	// 
	void Update ()
    {
        if (!MenuController.menuOpnOrCls && WaveMainController.actvWave && !PlayerController.gameOver)
        {
            GetComponent<NavMeshAgent>().enabled = true;
            if (enemy.active)
            {
                fps++;
                NavMeshAgent agent = GetComponent<NavMeshAgent>();
                agent.destination = goal.transform.position;

                if (!agent.pathPending)
                {
                    if (agent.remainingDistance <= agent.stoppingDistance)
                    {
                        if (!agent.hasPath || agent.velocity.sqrMagnitude == 0f)
                        {
                            if (fps % delay == 0)
                            {
                                PlayerController.CheckingIndicators(ref protectionT, ref blockProtection, ref healT, ref blockHeal, Enemie01.damage);
                            }
                            if (fps >= 99999999) fps = 0;
                        }
                    }
                }
            }
        }
        else
            GetComponent<NavMeshAgent>().enabled = false;
    }

    // 
    private void OnTriggerEnter(Collider other)
    {
        PlayerController.CheckingIndicators(ref protectionT, ref blockProtection, ref healT, ref blockHeal, Enemie01.through);
    }
}
