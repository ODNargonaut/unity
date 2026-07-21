using System.Collections;using System.Collections.Generic;using UnityEngine;using UnityEngine.UI;using System.IO;
using System;


/*     Данный компонент отвечает за историю результатов игрока  */
public class Records : MonoBehaviour{    [SerializeField] private GameObject str;    private GameObject[] listStr;    private static int counterAcvtR = 0;    public static bool actvListRecords = false;    public static bool clearArrItems = false;    public class TmpRecords : ICloneable
    {
        public string namePlayer = "";
        public long xp = 0;
        public long killZombie = 0;
        public long time = 0;


        //
        public TmpRecords() { }
        public TmpRecords(string name, long _xp, long kz, long tm)
        {
            namePlayer = name;
            xp = _xp;
            killZombie = kz;
            time = tm;
        }

        //
        public object Clone() { return new TmpRecords(this.namePlayer, this.xp, this.killZombie, this.time); }
    }    private static bool reset = false;

    // 
    private void OnGUI()
    {
        if (actvListRecords && !reset)
        {
            ListRecords(ref str);
            actvListRecords = false;
            clearArrItems = false;
            counterAcvtR = 1;
        }

        if (clearArrItems && counterAcvtR == 1)
        {
            for (int i = 0; i < listStr.Length; i++) Destroy(listStr[i]);
            clearArrItems = false;
            counterAcvtR = 0;
            if (reset) reset = false;
        }
    }

    // 
    public void ListRecords(ref GameObject str)
    {
        TmpRecords[] arrRecords = new TmpRecords[SortRecords().Length];
        int sz = arrRecords.Length;
        arrRecords = SortRecords();

        listStr = new GameObject[sz];
        
        for (int i = 0; i < sz; i++)
        {
            listStr[i] = Instantiate(str) as GameObject;
            listStr[i].transform.parent = transform;  // перемещает в дочернюю группу в место корня сцены

            int itm = 0;
            foreach (Text t in listStr[i].GetComponentsInChildren<Text>())
            {
                switch (itm)
                {
                    case 0: t.text = arrRecords[i].namePlayer; break;
                    case 1: t.text = decompNumCategories(arrRecords[i].xp); break;
                    case 2: t.text = decompNumCategories(arrRecords[i].killZombie); break;
                    case 3: t.text = TranslateTime(arrRecords[i].time); break;
                }
                itm++;
            }
        }
    }

    // 
    private TmpRecords[] SortRecords()
    {
        TmpRecords[] newArrRecords = OutputResults();
        int sz = newArrRecords.Length - 1;

        TmpRecords[] sortArrRecords = new TmpRecords[sz];


        for (int i = 0; i < sz; i++)
        {
            TmpRecords big = new TmpRecords();
            big.xp = -1;
            int ind = -1;

            for (int j = 0; j < sz; j++)
            {
                TmpRecords elm = newArrRecords[j];
                if (elm.xp == -1) continue;
                if (elm.xp > big.xp) { big = elm; ind = j; }
                else if (elm.xp == big.xp && elm.time > big.time) { big = elm; ind = j; }
            }
            sortArrRecords[i] = (TmpRecords)big.Clone();
            if (ind != -1) newArrRecords[ind].xp = -13;
        }

        return sortArrRecords;
    }

    // 
    private static string TranslateTime(long s)
    {
        string time = "";
        long d = 0;
        int h = 0;
        int m = 0;

        h = (int)s / 60 / 60;
        d = h / 24;
        h = h - (int)d * 24;

        s = s - (d * 24 + h) * 60 * 60;
        m = (int)s / 60;
        s = s - m * 60;

        time = d+"д "+h+"ч "+m+"мин "+s+"сек";

        if (d == 0) time = h+"ч "+m+"мин "+s+"сек";
        if (d == 0 && h == 0) time = m+"мин "+s+"сек";
        if (d == 0 && h == 0 && m == 0) time = s+"сек";
        if (d == 0 && h == 0 && m == 0 && s == 0) time = "-";

        return time;
    }

    // Разложение числа на разряды
    public string decompNumCategories(long nm)
    {
        /* Думаю над продолжением краткого решения */

        long[] categs = {-1,0,1,2,3,4,5,6,7,8};
        long[] n = {999,9999,99999,999999,9999999,99999999,999999999,9999999999,99999999999,999999999999};

        string stn = "";
        string res = "";

        for (int i = 0; i < n.Length; i++)
        {
            if (nm <= n[0]) { stn = nm + ""; break; }
            else if (nm <= n[i]) { stn = nm + ""; categs[i] = -1; break; } 
        }

        //int[] len = new int[stn.Length];
        //for (int i = 0; i < len.Length; i++) len[i] = i;

        for (int i = 0; i < stn.Length; i++)
        {
            if (i == 0 && categs[0] == -1) ;
            else if (i == 1 && categs[1] == -1) res += " ";
            else if (i == 2 && categs[2] == -1) res += " ";
            else if (i == 3 && categs[3] == -1) res += " ";
            else if ((i == 1 || i == 4) && categs[4] == -1) res += " ";
            else if ((i == 2 || i == 5) && categs[5] == -1) res += " ";
            else if ((i == 3 || i == 6) && categs[6] == -1) res += " ";
            else if ((i == 1 || i == 4 || i == 7) && categs[7] == -1) res += " ";
            else if ((i == 2 || i == 5 || i == 8) && categs[8] == -1) res += " ";
            else if ((i == 3 || i == 6 || i == 9) && categs[9] == -1) res += " ";
            res += stn[i];
        }

        return res;
    }    // 
    private static TmpRecords[] OutputResults()
    {
        /* ==== Output ==== */

        TmpRecords[] arrRecords;
        long sz;

        Dictionary<string, object> r = PlayerController.OutputData('r', DFile(), out sz);
        arrRecords = new TmpRecords[sz + 1];

        if (arrRecords.Length > 0)
        {
            List<object> l = (List<object>)r["records"];
            for (int i = 0; i < arrRecords.Length - 1; i++)
            {
                Dictionary<string, object> item = (Dictionary<string, object>)l[i];
                arrRecords[i] = new TmpRecords();
                arrRecords[i].namePlayer = (String)item["name"];
                arrRecords[i].xp = (long)item["xp"];
                arrRecords[i].killZombie = (long)item["killZombie"];
                arrRecords[i].time = (long)item["time"];
            }
        }

        return arrRecords;
    }

    // 
    public static void SaveResult()
    {
        /* ==== Add ==== */

        TmpRecords[] arrRecords = new TmpRecords[OutputResults().Length];
        int sz = arrRecords.Length - 1;
        arrRecords = OutputResults();

        DFile().Open(FileMode.Truncate, FileAccess.ReadWrite, FileShare.ReadWrite).Close();

        arrRecords[sz] = new TmpRecords();
        arrRecords[sz].namePlayer = DataPlayer.namePlayer;
        arrRecords[sz].xp = DataPlayer.xp;
        arrRecords[sz].killZombie = DataPlayer.killZombie;
        arrRecords[sz].time = DataPlayer.time;

        CheckValuesOnMax(ref arrRecords[sz]);

        WriteInFile(DFile(), PlayerController.DataByDefaultRecords[0]);
        for (int i = 0; i < arrRecords.Length; i++)
        {
            WriteInFile(DFile(), "{");
            WriteInFile(DFile(), "\"name\":\"" + arrRecords[i].namePlayer + "\",");
            WriteInFile(DFile(), "\"xp\":" + arrRecords[i].xp + ",");
            WriteInFile(DFile(), "\"killZombie\":" + arrRecords[i].killZombie + ",");
            WriteInFile(DFile(), "\"time\":" + arrRecords[i].time);
            WriteInFile(DFile(), "}");

            if (arrRecords.Length > 1 && i < arrRecords.Length - 1)
                WriteInFile(DFile(), ",");
        }
        WriteInFile(DFile(), "],\"lenght\":" + arrRecords.Length + "}");
    }

    // 
    private static void CheckValuesOnMax(ref TmpRecords tmpR)
    {
        if (tmpR.namePlayer.Length > 15)
        {
            string s = "";
            for (int i = 0; i < 15; i++)
                s += tmpR.namePlayer[i];
            tmpR.namePlayer = s;
        }

        if (tmpR.xp >= 999999999999) tmpR.xp = 999999999999;
        if (tmpR.killZombie >= 999999999999) tmpR.killZombie = 999999999999;
        if (tmpR.time >= 863913600) tmpR.time = 863913600;

    }

    // Возращает дескриптор файла
    public static FileInfo DFile() { return PlayerController.DFile('r'); }

    // Очистить файл
    public static void ClearFile() { PlayerController.ClearFile('r', out reset); }

    // Записать в конец файла
    public static void WriteInFile(FileInfo f, string st) { PlayerController.WriteInFile(f, st); }

    // Чтение файла
    public static void ReadFile(FileInfo f, out string data) { PlayerController.ReadFile(f, out data); }}