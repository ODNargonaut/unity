using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrapController : MonoBehaviour
{
    [SerializeField] private GameObject[] arrTraps = new GameObject[44];
    private static int oneTime = 1;


    // 
    private void Update()
    {
        if (!MenuController.menuOpnOrCls && WaveMainController.actvWave && !PlayerController.gameOver && oneTime == 1)
        {
            int[] active = new int[22];

            for (int i = 0; i < arrTraps.Length / 2; i++)  // по умолчанию активированно 50% ловушек
            {
                bool clone;
                int idTMP;
                do
                {
                    clone = false;
                    idTMP = arrTraps[Random.Range(0, arrTraps.Length)].GetComponent<Trap>().id;
                    for (int j = 0; j < active.Length; j++)
                    {
                        if (idTMP == active[j]) clone = true;
                    }
                } while (clone);
                if (!clone) active[i] = idTMP;
            }

            for (int i = 0; i < active.Length; i++)
            {
                for (int j = 0; j < arrTraps.Length; j++)
                {
                    Trap trap = arrTraps[j].GetComponent<Trap>();
                    if (active[i] == trap.id) trap.active = true;
                }
            }
            oneTime = 0;
        }
        else if (!WaveMainController.actvWave) oneTime = 1;
    }
}
