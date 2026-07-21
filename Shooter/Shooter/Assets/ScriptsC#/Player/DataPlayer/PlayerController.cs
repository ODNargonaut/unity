using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System.Text;
using MiniJSON;


/*

    Данный компонент отвечает за показатели игрока в игре 

*/
public class PlayerController : MonoBehaviour
{
    [SerializeField] private GameObject GUI_OnScrnAndInv;

    [SerializeField] private RectTransform blockHeal;
    [SerializeField] private RectTransform blockProtection;

    [SerializeField] private Text healT;
    [SerializeField] private Text protectionT;

    [SerializeField] private GameObject blockNotification;
    [SerializeField] private Text message_1;

    private static string[] path = { "./dt/r/", "./dt/sg/" };
    private static string[] fname = { "r.json", "sg.json" }; // "r.dat", "sg.dat"

    public static string[] DataByDefaultRecords = { "{\"records\":[", "],\"lenght\":0}" };
    public static string[] DataByDefaultSaveGame = { "{\"savegame\":[", "],\"lenght\":0}" };

    public static bool gameOver = false;

    public static int oneTime = 1;  // выполнить всего один раз

    private static bool activeNotification = false;
    private static string messageStr1 = "";


    // 
    private void Start()
    {
        // Рекорды
        CreateDir(path[0]);
        if (!DFile('r').Exists)
            WriteInFile(DFile('r'), DataByDefaultRecords[0] + DataByDefaultRecords[1]);

        // Сохраненные игровые данные
        CreateDir(path[1]);
        if (!DFile('g').Exists)
            WriteInFile(DFile('g'), DataByDefaultSaveGame[0] + DataByDefaultSaveGame[1]);
    }

    // 
    private void Update()
    {
        if (!MenuController.menuOpnOrCls)
        {
            if (DataPlayer.currentHealth <= 0)
            {
                GUI_OnScrnAndInv.SetActive(false);
                SoundController.stopMusic = true;

                /* Сохранение результатов игрока */
                Records.SaveResult();

                /* сброс данных! */
                DataPlayer.ByDefault();

                foreach (Weapons w in ListWeapons.arrWeapons) w.ByDefault();
                foreach (Healths h in ListHealths.arrHealths) h.ByDefault();
                foreach (Protections p in ListProtections.arrProtections) p.ByDefault();

                GameOverController.actvGUIGO = true;

                SoundController.ActvSound("gameOver");

                gameOver = true;

                EnemyController.ByDefault();
                WaveMainController.ByDefault();

                oneTime = 1;
            }
            if (!gameOver && oneTime == 1)
            {
                ScalePlayerByDefault(DataPlayer.currentHealth, DataPlayer.totalHealth, blockHeal, 1);
                ScalePlayerByDefault(DataPlayer.currentProtection, DataPlayer.totalProtection, blockProtection, 2);
                oneTime = 0;
            }

            if (activeNotification)
            {
                Notification(messageStr1);
                activeNotification = false;
            }
        }
    }

    // 
    public static void CheckingIndicators(ref Text protectionT, ref RectTransform blockProtection, ref Text healT, ref RectTransform blockHeal, float damage)
    {
        SoundController.ActvSound("playerDamage");
        if (DataPlayer.currentProtection > 0)
        {
            Message("-" + damage + " брони");
            DamagePlayer(ref DataPlayer.currentProtection, DataPlayer.totalProtection, protectionT, blockProtection, damage);
        }
        else if (DataPlayer.currentProtection <= 0)
        {
            Message("-" + damage + " здоровья");
            DamagePlayer(ref DataPlayer.currentHealth, DataPlayer.totalHealth, healT, blockHeal, damage);
        }
    }

    // 
    public static void DamagePlayer(ref float current, float total, Text HORP_T, RectTransform block_HORP, float damage)
    {
        float x = block_HORP.transform.position.x;
        float y = block_HORP.transform.position.y;
        float z = block_HORP.transform.position.z;

        if (current > 0)
        {
            current -= damage;  // этот урон был одресован числовому показателю
            /* а этот урон адресован шкале показателю */
            float nm = total - damage;               // фиксация урона
            damage = 197.0f - ((nm / total) * 197);  // 197 - ширина шкалы здоровья и брони на GUI OnScreen
            block_HORP.sizeDelta = new Vector2(block_HORP.sizeDelta.x - damage, block_HORP.sizeDelta.y);
            block_HORP.transform.position = new Vector3(x - damage / 2, y, z);
        }

        if (current <= 0)
        {
            current = 0;
            block_HORP.sizeDelta = new Vector2(0, block_HORP.sizeDelta.y);
            block_HORP.transform.position = new Vector3(42.47998f, y, z);
        }

        HORP_T.text = current + "/" + total;
    }

    // 
    private void ScalePlayerByDefault(float current, float total, RectTransform block_HORP, int scl)
    {
        float width = 197.0f;        // 197 - ширина шкалы здоровья и брони на GUI OnScreen
        float posX = 138.48f;
        float posY1 = 97.185f-6.0f;  // 6.0f - нужно из-за сдвига вверх, если если сдвинется то можно изменить!
        float posY2 = 32.09497f;
        float posZ = 0.0f;

        if (current < total && current > 0)
        {
            float damage = 0.0f;
            float nm = total - current;  // фиксация урона
            damage = (nm / total) * width;
            block_HORP.sizeDelta = new Vector2(width - damage, block_HORP.sizeDelta.y);
            block_HORP.transform.position = new Vector3(posX - damage / 2, scl==1?posY1:posY2, posZ);
        }
        else
        if (current == total)
        {
            block_HORP.sizeDelta = new Vector2(width, block_HORP.sizeDelta.y);
            block_HORP.transform.position = new Vector3(posX, scl==1?posY1:posY2, posZ);
        }

        if (current <= 0)
        {
            block_HORP.sizeDelta = new Vector2(0, block_HORP.sizeDelta.y);
            block_HORP.transform.position = new Vector3(42.47998f, scl==1?posY1:posY2, posZ);
        }
    }

    // 
    public static void Message(string st1)
    {
        activeNotification = true;
        messageStr1 = st1;
    }

    // 
    public void Notification(string st1)
    {
        blockNotification.SetActive(true);
        message_1.text = st1;
        StartCoroutine(HideNotification());
    }

    // 
    private IEnumerator HideNotification()
    {
        yield return new WaitForSeconds(0.5f);
        blockNotification.SetActive(false);
    }

    // 
    public static Dictionary<string, object> OutputData(char c, FileInfo df, out long sz)
    {
        string data;
        ReadFile(df, out data);

        Dictionary<string, object> dt = Json.Deserialize(data) as Dictionary<string, object>;
        sz = (long)dt["lenght"];

        return dt;
    }

    // Создать директорию
    public static void CreateDir(string path)
    {
        DirectoryInfo dir = new DirectoryInfo(path);
        dir.Create();
    }

    // Возращает дескриптор файла
    public static FileInfo DFile(char c)
    {
        string pth="", fn="";
        switch (c)
        {
            case 'r': pth = path[0]; fn = fname[0]; break;
            case 'g': pth = path[1]; fn = fname[1]; break;
        }

        FileInfo f = new FileInfo(pth + fn);
        return f;
    }

    // Очистить файл
    public static void ClearFile(char c, out bool reset)
    {
        string pth="", fn="";
        string[] dtByDefault = new string[2];
        reset = true;

        switch (c)
        {
            case 'r':
            {
                pth = path[0];
                fn = fname[0];
                dtByDefault = DataByDefaultRecords;
                Records.clearArrItems = true;
                break;
            }
            case 'g':
            {
                pth = path[1];
                fn = fname[1];
                dtByDefault = DataByDefaultSaveGame;
                break;
            }
        }

        DFile(c).Open(FileMode.Truncate, FileAccess.ReadWrite, FileShare.ReadWrite).Close();
        WriteInFile(DFile(c), dtByDefault[0] + dtByDefault[1]);
    }

    // Записать в конец файла
    public static void WriteInFile(FileInfo f, string st)
    {
        using (FileStream fs = f.Open(FileMode.Append, FileAccess.Write, FileShare.Write))
        {
            byte[] bst = Encoding.Default.GetBytes(st);
            fs.Write(bst, 0, bst.Length);

            fs.Close();
        }
    }

    // Чтение файла
    public static void ReadFile(FileInfo f, out string data)
    {
        data = "";
        using (FileStream fs = f.Open(FileMode.OpenOrCreate, FileAccess.Read, FileShare.Read))
        {
            for (int i = 0; i < fs.Length; i++)
                data += (char)fs.ReadByte();

            fs.Close();
        }
    }
}
