using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/*

    Данный компонент контралирует весь процесс игры и является главным контроллером
 
*/
public class WaveMainController : MonoBehaviour
{
    [SerializeField] private GameObject blockNextWave;
    [SerializeField] private GameObject blockEndWave;

    [SerializeField] private Text NumNextWave;
    [SerializeField] private Text TimeNextWave;

    [SerializeField] private Text ResultTimeWave;
    [SerializeField] private Text ResultMoneyWave;
    [SerializeField] private Text ResultXPWave;

    [SerializeField] private GameObject blockTimeNextWave;
    [SerializeField] private GameObject blockTimeEndWave;

    [SerializeField] private Text timerNextWave;
    [SerializeField] private Text timerEndWave;

    private static int NumWave = 0;
    public static bool actvWave = false;

    private static float delayNext = 13.1f;  // запилил под длительность звука
    private static float delayEnd = 5.15f;   // запилил под длительность звука
    private static float byDefaultTimerNext = 15.0f;
    private static float byDefaultTimerEnd = 360.0f;
    private static float timerNext = 0.0f;
    private static float timerEnd = 0.0f;
    private static float resTime = 0.0f;

    private static long resMoney = 100;
    private static long resXP = 25;

    private static float secondSound = 0.0f;
    private static bool oneTime = true;

    private enum IncreaseRes
    {
        resMoney = 15,
        resXP = 7
    }

    private enum IncreaseHP
    {
        Health = 5,
        Protection = 3
    }

    public static bool showBlockWave = false;

    public static int oneTimeW = 1;

    private class ActionsAfterPause
    {
        public static GameObject blockWave;
        public static bool actv;


        // 
        public static void ShowBlockWave() { showBlockWave = false; }
        
        // 
        public static void BlockWave() { blockWave.SetActive(false); }
        
        // 
        public static void ActvWave() { actvWave = actv; }
    }


    // 
    private void Start()
    {
        timerNext = byDefaultTimerNext;
        timerEnd = byDefaultTimerEnd;
    }

    // 
    private void Update()
    {
        if (!MenuController.menuOpnOrCls && !PlayerController.gameOver)
        {
            if (!actvWave)
            {
                Countdown(ref timerNext, byDefaultTimerNext, ref showBlockWave, ref blockTimeNextWave, ref timerNextWave, ref blockNextWave, ref TimeNextWave, true);
            }
            else
            {
                Countdown(ref timerEnd, byDefaultTimerEnd, ref showBlockWave, ref blockTimeEndWave, ref timerEndWave, ref blockEndWave, ref ResultTimeWave, false);
            }
        }
        if (PlayerController.gameOver && oneTimeW == 1)
        {
            blockTimeNextWave.SetActive(false);
            blockTimeEndWave.SetActive(false);

            blockNextWave.SetActive(false);
            blockEndWave.SetActive(false);
            oneTimeW = 0;

            // DataPlayer.time += (long)(byDefaultTimerEnd - timerEnd);
        }
    }

    // 
    private void Countdown(ref float timer, float byDefaultTimer, ref bool showBlockWave, ref GameObject blockTimeWave, ref Text timerWaveT, ref GameObject blockWave, ref Text timeWave, bool nmW)
    {
        if (timer > 0 && !showBlockWave)
        {
            blockTimeWave.SetActive(true);
            timerWaveT.text = TranslateTime((timer -= Time.deltaTime), nmW);
            if ((EnemyController.currentAimKillZombie <= 0 || timer <= 0) && actvWave)
            {
                EnemyController.ByDefault();
                resTime = byDefaultTimerEnd - timer;
                timer = 0.0f;
                secondSound = 0.0f;
            }
        }
        else if (timer <= 0 && !showBlockWave)
        {
            showBlockWave = true;
            timer = byDefaultTimer;
            blockTimeWave.SetActive(false);

            blockWave.SetActive(true);
            if (nmW)
            {
                SoundController.ActvSound("waveNext");

                NumNextWave.text = ++NumWave + "";
                if (EnemyController.numZ < EnemyController.maxNumZ) EnemyController.numZ++;
                else EnemyController.numZ = 0;
                EnemyController.totalAimKillZombieByDefault += 1;
                EnemyController.currentAimKillZombie = EnemyController.totalAimKillZombieByDefault;

                Enemie01.healthByDefault += 17;
                Enemie01.damageByDefault += 1;
                Enemie01.throughByDefault += 1;
                

                EnemyController.stop = false;

                resMoney += (long)IncreaseRes.resMoney;
                resXP += (long)IncreaseRes.resXP;
            }
            else
            {
                SoundController.ActvSound("waveEnd");
                DataPlayer.time += (long)resTime;
                Percentages();

                DataPlayer.money += resMoney;
                DataPlayer.xp += resXP;
                ResultMoneyWave.text = "+" + resMoney + "₽";
                ResultXPWave.text = "+" + resXP + "XP";
            }

            if (resTime <= 0.0f) resTime = byDefaultTimerEnd; 
            timeWave.text = TranslateTime(nmW ? byDefaultTimerEnd : resTime);

            ActionsAfterPause.blockWave = blockWave;
            ActionsAfterPause.actv = nmW;
            if (!nmW) ActionsAfterPause.ActvWave();
            StartCoroutine(HideBlockWave(nmW));

            secondSound = 0.0f;
            oneTime = true;
        }
    }

    // 
    private IEnumerator HideBlockWave(bool nmW)
    {
        yield return new WaitForSeconds(nmW?delayNext:delayEnd);
        ActionsAfterPause.ShowBlockWave();
        ActionsAfterPause.BlockWave();
        ActionsAfterPause.ActvWave();
    }

    // 
    private static string TranslateTime(float sec, bool waveNE=false)
    {
        int s = (int)sec;
        string time = "";
        int h = 0;
        int m = 0;

        if (oneTime && secondSound == 0.0f)
        {
            secondSound = (waveNE?5.0f:10.0f);
            oneTime = false;
        }
        else if (s <= secondSound && !oneTime)
        {
            SoundController.ActvSound("tiktak");
            secondSound--;
        }

        h = s / 60 / 60;

        s = s - h * 60 * 60;
        m = s / 60;
        s = s - m * 60;

        if (h > 9) time += h+":";
        else time += "0"+h+":";
        if (m > 9) time += m + ":";
        else time += "0" + m + ":";
        if (s > 9) time += s;
        else time += "0" + s;

        return time;
    }

    private void Percentages()
    {
        float current = EnemyController.currentAimKillZombie;
        float total = EnemyController.totalAimKillZombieByDefault;
        float killZombie = 1.0f - current / total;

        if (killZombie >= 0.9f)
        {
            DataPlayer.totalHealth += (float)IncreaseHP.Health;
            DataPlayer.totalProtection += (float)IncreaseHP.Protection;
        }
        else if (0.75f <= killZombie && killZombie <= 0.9f)
        {
            resMoney = (long)(resMoney * 0.7f);
            resXP    = (long)(resXP * 0.78f);

            DataPlayer.totalHealth     += (float)IncreaseHP.Health;
            DataPlayer.totalProtection += (float)IncreaseHP.Protection;
        }
        else if (0.5f <= killZombie && killZombie <= 0.75f)
        {
            resMoney = (long)(resMoney * 0.6f);
            resXP    = (long)(resXP * 0.63f);
        }
        else if (0.4f <= killZombie && killZombie <= 0.5f)
        {
            resMoney = (long)(resMoney * 0.5f);
            resXP    = (long)(resXP * 0.25f);
        }
        else if (0.1f <= killZombie && killZombie < 0.4f)
        {
            resMoney = (long)(resMoney * 0.05f);
            resXP    = (long)(resXP * 0.06f);
        }
        if (killZombie < 0.1f)
        {
            resMoney = 0;
            resXP    = (long)(resXP * 0.03f);
        }
    }

    // 
    public static void ByDefault()
    {
        NumWave = 0;
        actvWave = false;

        timerNext = byDefaultTimerNext;
        timerEnd = byDefaultTimerEnd;

        EnemyController.currentAimKillZombie = EnemyController.totalAimKillZombieByDefault;

        resTime = 0.0f;
        resMoney = 100;
        resXP = 25;

        showBlockWave = false;
    }
}
