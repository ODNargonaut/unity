using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public interface Healths
{
    int Item { get; set; }

    /* Данные лечения */
    int    ID { get; }
    int  Heal { get; }
    int Money { get; set; }

    void Add();
    void ByDefault();
}

/*

    Данный компонент отвечает за раздел исцеления
     
*/
public class ListHealths : MonoBehaviour
{
    public static int id = -1;

    public static int selectedElem = 301;

    public static Healths[] arrHealths =
    {
        new Plaster(),
        new Leaf(),
        new MegaHeal()
    };


    // Информация об исцелении
    public void InfoAboutHeal(Text heal, Text money)
    {
        foreach (Healths h in arrHealths)
        {
            if (id == h.ID)
            {
                heal.text = h.Heal + "";
                money.text = GetComponent<InventoryUI>().decompNumCategories(h.Money);
            }
        }
    }

    // 
    public void Buy(Text heal, Text money)
    {
        foreach (Healths h in arrHealths)
        {
            if (id == h.ID)
            {
                if (DataPlayer.money >= h.Money)
                {
                    SoundController.ActvSound("buy");
                    DataPlayer.money -= h.Money;
                    InfoAboutHeal(heal, money);
                    h.Add();
                }
                else if (DataPlayer.money < h.Money)
                    SoundController.ActvSound("notAvailable");
            }
        }
    }
}
