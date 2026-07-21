using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public interface Weapons
{
    bool Buy { get; set; }  // Покупка товара

             /* Улучшение товара */
    bool          Improve { get; set; }
    int     ImproveDamage { get; set; }
    int   ImproveDistance { get; set; }
    float ImproveRecharge { get; set; }
    int      ImproveMoney { get; set; }

             /* Данные орижия */
    int         ID { get; }
    int     Damage { get; set; }
    int     Bullet { get; set; }
    int       Clip { get; set; }
    int   Distance { get; set; }
    float Recharge { get; set; }
    int      Money { get; set; }

             /* Кол-во пуль за выстрел */
    bool numBulletsAtTime { get; set; }
    float delayBetweenShots { get; set; }

    void ImproveMethod();
    bool CheckMax();
    int currentMaxNumBullets();
    void ByDefault();
}

/*

    Данный компонент отвечает за раздел оружий
     
*/
public class ListWeapons : MonoBehaviour
{
    [SerializeField] private GameObject Model_3D_Gun;
    [SerializeField] private GameObject Model_3D_AK47;

    [SerializeField] private GameObject selectedObj;

    [SerializeField] private GameObject improveBtn;

    public static int id = -1;

    public static int selectedElem = 2;

    public static Weapons[] arrWeapons =
    {
        new SniperRifle(),
        new Gun(),
        new AK47()
    };


    // 
    private void Start()
    {
        DataPlayer.purchasedWeapons[0] = Gun.id;
    }

    // Информация об оружии
    public void InfoAboutWeapon(Text damage, Text numOfBullet, Text distance, Text recharge, Text money, Text improveDamage, Text improveDistance, Text improveRecharge)
    {
        foreach (Weapons w in arrWeapons)
        {
            if (id == w.ID)
            {
                damage.text = w.Damage + "";
                numOfBullet.text = w.Bullet + "/" + w.Clip;
                distance.text = w.Distance + "m";
                recharge.text = w.Recharge + "";

                if (w.Buy)
                {
                    improveDamage.text = "+" + w.ImproveDamage;
                    improveDistance.text = "+" + w.ImproveDistance;
                    improveRecharge.text = "-" + w.ImproveRecharge;
                    money.text = GetComponent<InventoryUI>().decompNumCategories(w.ImproveMoney);
                }
                else
                    money.text = GetComponent<InventoryUI>().decompNumCategories(w.Money);
            }
        }
    }

    // 
    public void Buy(Text damage, Text numOfBullet, Text distance, Text recharge, Text money, Text improveDamage, Text improveDistance, Text improveRecharge)
    {
        foreach (Weapons w in arrWeapons)
        {
            if (id == w.ID)
            {
                if (DataPlayer.money >= w.Money)
                {
                    SoundController.ActvSound("buy");
                    DataPlayer.money -= w.Money;
                    w.Money = 0;
                    w.Buy = true;

                    bool nn = true;
                    int sz = DataPlayer.purchasedWeapons.Length;
                    for (int i = 0; i < sz; i++)
                        if (DataPlayer.purchasedWeapons[i] == 0 && nn)
                        {
                            DataPlayer.purchasedWeapons[i] = w.ID;
                            nn = false;
                        }

                    InfoAboutWeapon(damage, numOfBullet, distance, recharge, money, improveDamage, improveDistance, improveRecharge);
                    gameObject.SetActive(false);
                    improveBtn.SetActive(true);
                    selectedObj.SetActive(true);
                }
                else if (DataPlayer.money < w.Money)
                    SoundController.ActvSound("notAvailable");
            }
        }
    }

    // 
    public void ImproveWeapon(Text damage, Text numOfBullet, Text distance, Text recharge, Text money, Text improveDamage, Text improveDistance, Text improveRecharge)
    {
        foreach (Weapons w in arrWeapons)
        {
            if (id == w.ID)
            {
                if (DataPlayer.money >= w.ImproveMoney)
                {
                    SoundController.ActvSound("improve");
                    DataPlayer.money -= w.ImproveMoney;
                    w.ImproveMethod();
                    InfoAboutWeapon(damage, numOfBullet, distance, recharge, money, improveDamage, improveDistance, improveRecharge);
                }
                else if (DataPlayer.money < w.ImproveMoney)
                    SoundController.ActvSound("notAvailable");

                if (w.CheckMax()) gameObject.SetActive(false);
            }
        }
    }
}
