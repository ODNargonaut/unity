using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public interface Protections
{
    int Item { get; set; }

    /* Данные брони */
    int         ID { get; }
    int Protection { get; }
    int      Money { get; set; }

    void Add();
    void ByDefault();
}

/*

    Данный компонент отвечает за раздел брони
     
*/
public class ListProtections : MonoBehaviour
{
    public static int id = 401;

    public static int selectedElem = 401;

    public static Protections[] arrProtections =
    {
        new Armor(),
        new MegaArmor(),
        new ShieldPlus()
    };


    // Информация об броне
    public void InfoAboutProtection(Text protection, Text money)
    {
        foreach (Protections p in arrProtections)
        {
            if (id == p.ID)
            {
                protection.text = p.Protection + "";
                money.text = GetComponent<InventoryUI>().decompNumCategories(p.Money);
            }
        }
    }

    // 
    public void Buy(Text protection, Text money)
    {
        foreach (Protections p in arrProtections)
        {
            if (id == p.ID)
            {
                if (DataPlayer.money >= p.Money)
                {
                    SoundController.ActvSound("buy");
                    DataPlayer.money -= p.Money;
                    InfoAboutProtection(protection, money);
                    p.Add();
                }
                else if (DataPlayer.money < p.Money)
                    SoundController.ActvSound("notAvailable");
            }
        }
    }
}
