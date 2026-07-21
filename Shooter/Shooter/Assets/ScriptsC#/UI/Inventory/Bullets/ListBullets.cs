using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public interface Bullets
{
    /* Данные патронов */
    int     ID { get; }
    int Damage { get; }
    int Bullet { get; }
    int   Clip { get; }
    int  Money { get; set; }

    void Add();

    int CurrentBullets();  // текущее патроны
    int BulletsMax();      // максимальное кол-во патронов

    int CurrentClip();  // текущее обоймы
    int ClipMax();      // максимальное кол-во обойм
}

/*

    Данный компонент отвечает за раздел патронов
     
*/
public class ListBullets : MonoBehaviour
{
    public int id = -1;

    public Bullets[] arrBullets =
    {
        new BulletSniperRifle(),
        new BulletGun(),
        new BulletAK47()
    };


    // Информация об патронах
    public void InfoAboutBullet(Text damage, Text numOfBullet, Text money)
    {
        foreach (Bullets b in arrBullets)
        {
            if (id == b.ID)
            {
                damage.text = b.Damage + "";
                numOfBullet.text = b.Bullet + "/" + b.Clip;
                money.text = GetComponent<InventoryUI>().decompNumCategories(b.Money);
            }
        }
    }

    // 
    public void Buy(Text damage, Text numOfBullet, Text money)
    {
        foreach (Bullets b in arrBullets)
        {
            if (id == b.ID)
            {
                if (DataPlayer.money >= b.Money)
                {
                    if (b.CurrentBullets() < b.BulletsMax() && b.CurrentClip() < b.ClipMax())
                    {
                        SoundController.ActvSound("buy");
                        DataPlayer.money -= b.Money;
                        InfoAboutBullet(damage, numOfBullet, money);
                        b.Add();
                    }
                    else 
                        SoundController.ActvSound("notAvailable");
                }
                else if (DataPlayer.money < b.Money)
                    SoundController.ActvSound("notAvailable");
            }
        }
    }
}
