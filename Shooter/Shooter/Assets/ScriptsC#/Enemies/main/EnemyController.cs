using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;


/*

    Данный компонетн отвечает за создание врагов и передаче им необходимых данных.
     
*/
public class EnemyController : MonoBehaviour
{
    [SerializeField] private GameObject enemie01;
    [SerializeField] private GameObject enemie02;
    [SerializeField] private GameObject enemie03;
    [SerializeField] private GameObject enemie04;
    [SerializeField] private GameObject enemie05;
    [SerializeField] private GameObject enemie06;

    [SerializeField] private AudioClip[] voicesZ = new AudioClip[7];

    private GameObject[] enemys = new GameObject[6];

    public GameObject player;

    [SerializeField] private RectTransform blockHeal;
    [SerializeField] private RectTransform blockProtection;

    [SerializeField] private Text healT;
    [SerializeField] private Text protectionT;

    private static GameObject[] enemieObj = new GameObject[100];
    public static int numZ = 10;
    public static int maxNumZ = 20;               // максимум x20 зомби за раз
    public static int totalAimKillZombieByDefault = 10;
    public static int currentAimKillZombie = 0;  // цель - убить кол-во зомби за волну
    public static bool stop = true;


    // 
    void Start ()
    {
        enemys[0] = enemie01;
        enemys[1] = enemie02;
        enemys[2] = enemie05;
        enemys[3] = enemie04;
        enemys[4] = enemie03;
        enemys[5] = enemie06;
    }
	
	// 
	void Update ()
    {
        if (!MenuController.menuOpnOrCls && !stop && WaveMainController.actvWave && !PlayerController.gameOver)
        {   
            for (int i = 0; i < numZ; i++)
            {
                if (enemieObj[i] == null)
                {
                    enemieObj[i] = Instantiate(enemys[Random.Range(0, enemys.Length-1)]) as GameObject;
                    enemieObj[i].transform.position = new Vector3(Random.Range(-100.0f, 72.0f), 0, Random.Range(-70.0f, 70.0f));
                    enemieObj[i].transform.Rotate(0, Random.Range(0, 360), 0);
                    enemieObj[i].GetComponent<MovementEnemie>().goal = player;
                    enemieObj[i].GetComponent<MovementEnemie>().healT = healT;
                    enemieObj[i].GetComponent<MovementEnemie>().blockHeal = blockHeal;
                    enemieObj[i].GetComponent<MovementEnemie>().protectionT = protectionT;
                    enemieObj[i].GetComponent<MovementEnemie>().blockProtection = blockProtection;
                    enemieObj[i].GetComponent<AudioSource>().clip = voicesZ[Random.Range(0, voicesZ.Length-1)];
                    enemieObj[i].GetComponent<AudioSource>().Play();
                }
            }
        }
    }

    // 
    public static void PlaySoundVoice()
    {
        if (WaveMainController.actvWave)
        {
            for (int i = 0; i < numZ; i++)
            {
                if (enemieObj[i].GetComponent<Enemie01>().active)
                    enemieObj[i].GetComponent<AudioSource>().Play();
            }
        }
    }

    // 
    public static void PauseSoundVoice()
    {
        if (WaveMainController.actvWave)
        {
            for (int i = 0; i < numZ; i++)
            {
                if (enemieObj[i].GetComponent<Enemie01>().active)
                    enemieObj[i].GetComponent<AudioSource>().Pause();
            }
        }
    }

    // 
    public static void ByDefault()
    {
        if (WaveMainController.actvWave || PlayerController.gameOver)
        {
            stop = true;
            for (int i = 0; i < numZ; i++)
            {
                if (enemieObj[i] as GameObject == null) break;
                enemieObj[i].GetComponent<NavMeshAgent>().enabled = false;
                enemieObj[i].GetComponent<Enemie01>().active = false;
                Destroy(enemieObj[i]);
            }
            enemieObj = new GameObject[100];
        }
    }
}
