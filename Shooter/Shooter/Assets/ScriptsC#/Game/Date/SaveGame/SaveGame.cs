using System.Collections;using System.Collections.Generic;using UnityEngine;using UnityEngine.UI;using System.IO;
using System;


/*

    Данный компонент отвечает за сохранение текущих данных в игре
 
*/
public class SaveGame : MonoBehaviour
{    private static bool reset = false;


    // 
    public static void DataInitialization()
    {
        OutputData();
    }    // 
    private static void OutputData()
    {
        /* ==== Output ==== */

        long sz = 0;
        Dictionary<string, object> sg = PlayerController.OutputData('g', DFile(), out sz);
        
        Dictionary<string, object> item = ProcessedData(sg, "savegame", 0);

        DataPlayer.currentPos.x = (float)(double)item["posX"];
        DataPlayer.currentPos.y = (float)(long)item["posY"];
        DataPlayer.currentPos.z = (float)(double)item["posZ"];

        DataPlayer.currentHealth         = (long)item["currentHealth"];
        DataPlayer.totalHealth           = (long)item["totalHealth"];
        DataPlayer.currentProtection     = (long)item["currentProtection"];
        DataPlayer.totalProtection       = (long)item["totalProtection"];
        DataPlayer.money                 = (long)item["money"];

        Plaster.plaster   = (int)(long)item["plaster"];
        Leaf.leaf         = (int)(long)item["leaf"];
        MegaHeal.megaHeal = (int)(long)item["megaHeal"];

        Armor.armor           = (int)(long)item["armor"];
        MegaArmor.megaArmor   = (int)(long)item["megaArmor"];
        ShieldPlus.shieldPlus = (int)(long)item["shieldPlus"];

        for (int i = 0; i < DataPlayer.purchasedWeapons.Length; i++)
            DataPlayer.purchasedWeapons[i] = (int)(long)((List<object>)item["purchasedWeapons"])[i];


        Dictionary<string, object> listWeapons = new Dictionary<string, object>();

        
        listWeapons = ProcessedData(item, "weapons", 0);
        Dictionary<string, object> gun = (Dictionary<string, object>)listWeapons["gun"];
        Gun.buy      = (bool)gun["buy"];
        Gun.damage   = (int)(long)gun["damage"];
        Gun.bullet   = (int)(long)gun["bullet"];
        Gun.delayShot = (float)(double)gun["delayShot"];
        Gun.numberBulletsAtTime = (bool)gun["numberBulletsAtTime"];
        Gun.clip     = (int)(long)gun["clip"];
        Gun.distance = (int)(long)gun["distance"];
        Gun.recharge = (float)(double)gun["recharge"];
        Gun.money    = (int)(long)gun["money"];
        Gun.improve         = (bool)gun["improve"];
        Gun.improveDamage   = (int)(long)gun["improveDamage"];
        Gun.improveDistance = (int)(long)gun["improveDistance"];
        Gun.improveRecharge = (float)(double)gun["improveRecharge"];
        Gun.improveMoney    = (int)(long)gun["improveMoney"];


        listWeapons = ProcessedData(item, "weapons", 1);
        Dictionary<string, object> ak47 = (Dictionary<string, object>)listWeapons["ak47"];
        AK47.buy      = (bool)ak47["buy"];
        AK47.damage   = (int)(long)ak47["damage"];
        AK47.bullet   = (int)(long)ak47["bullet"];
        AK47.delayShot = (float)(double)ak47["delayShot"];
        AK47.numberBulletsAtTime = (bool)ak47["numberBulletsAtTime"];
        AK47.clip     = (int)(long)ak47["clip"];
        AK47.distance = (int)(long)ak47["distance"];
        AK47.recharge = (float)(double)ak47["recharge"];
        AK47.money    = (int)(long)ak47["money"];
        AK47.improve         = (bool)ak47["improve"];
        AK47.improveDamage   = (int)(long)ak47["improveDamage"];
        AK47.improveDistance = (int)(long)ak47["improveDistance"];
        AK47.improveRecharge = (float)(double)ak47["improveRecharge"];
        AK47.improveMoney    = (int)(long)ak47["improveMoney"];

        listWeapons = ProcessedData(item, "weapons", 2);
        Dictionary<string, object> snr = (Dictionary<string, object>)listWeapons["sniperRifle"];
        SniperRifle.buy      = (bool)snr["buy"];
        SniperRifle.damage   = (int)(long)snr["damage"];
        SniperRifle.bullet   = (int)(long)snr["bullet"];
        SniperRifle.delayShot = (float)(double)snr["delayShot"];
        SniperRifle.numberBulletsAtTime = (bool)snr["numberBulletsAtTime"];
        SniperRifle.clip     = (int)(long)snr["clip"];
        SniperRifle.distance = (int)(long)snr["distance"];
        SniperRifle.recharge = (float)(double)snr["recharge"];
        SniperRifle.money    = (int)(long)snr["money"];
        SniperRifle.improve         = (bool)snr["improve"];
        SniperRifle.improveDamage   = (int)(long)snr["improveDamage"];
        SniperRifle.improveDistance = (int)(long)snr["improveDistance"];
        SniperRifle.improveRecharge = (float)(double)snr["improveRecharge"];
        SniperRifle.improveMoney    = (int)(long)snr["improveMoney"];
    }

    private static Dictionary<string, object> ProcessedData(Dictionary<string, object> s, string st, int n)
    {
        List<object> l = (List<object>)s[st];
        return (Dictionary<string, object>)l[n];
    }

    // В очереди разработки
    private void InitializationDtW()
    {
        
    }

    // 
    public static void SaveData()
    {
        /* ==== Add ==== */

        DFile().Open(FileMode.Truncate, FileAccess.ReadWrite, FileShare.ReadWrite).Close();
        
        int[] id = new int[DataPlayer.purchasedWeapons.Length];
        id = DataPlayer.purchasedWeapons;

        WriteInFile(DFile(), PlayerController.DataByDefaultSaveGame[0]);
        
        WriteInFile(DFile(), "{");

        WriteInFile(DFile(), "\"posX\":" + DataPlayer.currentPos.x + ",");
        WriteInFile(DFile(), "\"posY\":" + DataPlayer.currentPos.y + ",");
        WriteInFile(DFile(), "\"posZ\":" + DataPlayer.currentPos.z + ",");

        WriteInFile(DFile(), "\"currentHealth\":"     + DataPlayer.currentHealth + ",");
        WriteInFile(DFile(), "\"totalHealth\":"       + DataPlayer.totalHealth + ",");
        WriteInFile(DFile(), "\"currentProtection\":" + DataPlayer.currentProtection + ",");
        WriteInFile(DFile(), "\"totalProtection\":"   + DataPlayer.totalProtection + ",");
        WriteInFile(DFile(), "\"money\":"      + DataPlayer.money + ",");

        WriteInFile(DFile(), "\"plaster\":"    + Plaster.plaster + ",");
        WriteInFile(DFile(), "\"leaf\":"       + Leaf.leaf + ",");
        WriteInFile(DFile(), "\"megaHeal\":"   + MegaHeal.megaHeal + ",");

        WriteInFile(DFile(), "\"armor\":"      + Armor.armor + ",");
        WriteInFile(DFile(), "\"megaArmor\":" + MegaArmor.megaArmor + ",");
        WriteInFile(DFile(), "\"shieldPlus\":" + ShieldPlus.shieldPlus + ",");

        WriteInFile(DFile(), "\"purchasedWeapons\":[" + id[0] + "," + id[1] + "," + id[2] + "],");
        WriteInFile(DFile(), "\"weapons\":[");

            WriteInFile(DFile(), "{\"gun\":{");
                WriteInFile(DFile(), "\"buy\":" + (Gun.buy?"true":"false") + ",");
                WriteInFile(DFile(), "\"damage\":"   + Gun.damage + ",");
                WriteInFile(DFile(), "\"bullet\":"   + Gun.bullet + ",");
                WriteInFile(DFile(), "\"delayShot\":" + Gun.delayShot + ",");
                WriteInFile(DFile(), "\"numberBulletsAtTime\":" + (Gun.numberBulletsAtTime?"true":"false") + ",");
                WriteInFile(DFile(), "\"clip\":"     + Gun.clip + ",");
                WriteInFile(DFile(), "\"distance\":" + Gun.distance + ",");
                WriteInFile(DFile(), "\"recharge\":" + Gun.recharge + ",");
                WriteInFile(DFile(), "\"money\":"    + Gun.money + ",");
                WriteInFile(DFile(), "\"improve\":"         + (Gun.improve?"true":"false") + ",");
                WriteInFile(DFile(), "\"improveDamage\":"   + Gun.improveDamage + ",");
                WriteInFile(DFile(), "\"improveDistance\":" + Gun.improveDistance + ",");
                WriteInFile(DFile(), "\"improveRecharge\":" + Gun.improveRecharge + ",");
                WriteInFile(DFile(), "\"improveMoney\":"    + Gun.improveMoney);
            WriteInFile(DFile(), "}},");

            WriteInFile(DFile(), "{\"ak47\":{");
                WriteInFile(DFile(), "\"buy\":" + (AK47.buy?"true":"false") + ",");
                WriteInFile(DFile(), "\"damage\":"   + AK47.damage + ",");
                WriteInFile(DFile(), "\"bullet\":"   + AK47.bullet + ",");
                WriteInFile(DFile(), "\"delayShot\":" + AK47.delayShot + ",");
                WriteInFile(DFile(), "\"numberBulletsAtTime\":" + (AK47.numberBulletsAtTime?"true":"false") + ",");
                WriteInFile(DFile(), "\"clip\":"     + AK47.clip + ",");
                WriteInFile(DFile(), "\"distance\":" + AK47.distance + ",");
                WriteInFile(DFile(), "\"recharge\":" + AK47.recharge + ",");
                WriteInFile(DFile(), "\"money\":"    + AK47.money + ",");
                WriteInFile(DFile(), "\"improve\":"         + (AK47.improve?"true":"false") + ",");
                WriteInFile(DFile(), "\"improveDamage\":"   + AK47.improveDamage + ",");
                WriteInFile(DFile(), "\"improveDistance\":" + AK47.improveDistance + ",");
                WriteInFile(DFile(), "\"improveRecharge\":" + AK47.improveRecharge + ",");
                WriteInFile(DFile(), "\"improveMoney\":"    + AK47.improveMoney);
            WriteInFile(DFile(), "}},");
                
            WriteInFile(DFile(), "{\"sniperRifle\":{");
                WriteInFile(DFile(), "\"buy\":" + (SniperRifle.buy?"true":"false") + ",");
                WriteInFile(DFile(), "\"damage\":"   + SniperRifle.damage + ",");
                WriteInFile(DFile(), "\"bullet\":"   + SniperRifle.bullet + ",");
                WriteInFile(DFile(), "\"delayShot\":" + SniperRifle.delayShot + ",");
                WriteInFile(DFile(), "\"numberBulletsAtTime\":" + (SniperRifle.numberBulletsAtTime?"true":"false") + ",");
                WriteInFile(DFile(), "\"clip\":"     + SniperRifle.clip + ",");
                WriteInFile(DFile(), "\"distance\":" + SniperRifle.distance + ",");
                WriteInFile(DFile(), "\"recharge\":" + SniperRifle.recharge + ",");
                WriteInFile(DFile(), "\"money\":"    + SniperRifle.money + ",");
                WriteInFile(DFile(), "\"improve\":"         + (SniperRifle.improve?"true":"false") + ",");
                WriteInFile(DFile(), "\"improveDamage\":"   + SniperRifle.improveDamage + ",");
                WriteInFile(DFile(), "\"improveDistance\":" + SniperRifle.improveDistance + ",");
                WriteInFile(DFile(), "\"improveRecharge\":" + SniperRifle.improveRecharge + ",");
                WriteInFile(DFile(), "\"improveMoney\":"    + SniperRifle.improveMoney);
            WriteInFile(DFile(), "}}");

       WriteInFile(DFile(), "]");

       WriteInFile(DFile(), "}");

        WriteInFile(DFile(), "],\"lenght\":1}");
    }

    // Возращает дескриптор файла
    public static FileInfo DFile() { return PlayerController.DFile('g'); }

    // Очистить файл
    public void ClearFile() { PlayerController.ClearFile('g', out reset); }

    // Записать в конец файла
    public static void WriteInFile(FileInfo f, string st) { PlayerController.WriteInFile(f, st); }

    // Чтение файла
    public static void ReadFile(FileInfo f, out string data) { PlayerController.ReadFile(f, out data); }
}
