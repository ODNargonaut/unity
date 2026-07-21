using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/*

    Данный компонент отвечает за объект-сюрприз в игре
 
*/
public class Surprise : MonoBehaviour
{
    public bool active = true;

    public int currentHealth = 50;
    public int totalHealth = 50;

    private enum TitleGifts
    {
        Bullets = 0,
        Health = 1,
        Protection = 2,
        Money = 3,
        Damage = 4
    }
    private enum GiftsMoney
    {
        Money_10 = 10,
        Money_50 = 50,
        Money_100 = 100,
        Money_110 = 110,
        Money_150 = 150
    }
    private enum GodsWrath
    {
        Wrath_x1 = 1,
        Wrath_x2 = 2,
        Wrath_x3 = 5,
        Wrath_x4 = 7,
        Wrath_x5 = 10,
        Wrath_x6 = 15,
        Wrath_x7 = 25,
        Wrath_x8 = 35,
        Wrath_x9 = 45,
        Wrath_x10 = 55
    }
    private int[][] gifts = new int[5][];


    // 
    private void Start()
    {
        gifts[0] = new int[13];
        gifts[0][0] = BulletSniperRifle.id;
        gifts[0][1] = (int)GodsWrath.Wrath_x1;
        gifts[0][2] = (int)GodsWrath.Wrath_x2;
        gifts[0][3] = (int)GodsWrath.Wrath_x3;
        gifts[0][4] = Gun.id;
        gifts[0][5] = (int)GodsWrath.Wrath_x4;
        gifts[0][6] = (int)GodsWrath.Wrath_x5;
        gifts[0][7] = (int)GodsWrath.Wrath_x6;
        gifts[0][8] = AK47.id;
        gifts[0][9] = (int)GodsWrath.Wrath_x7;
        gifts[0][10] = (int)GodsWrath.Wrath_x8;
        gifts[0][11] = (int)GodsWrath.Wrath_x9;
        gifts[0][12] = (int)GodsWrath.Wrath_x10;

        gifts[1] = new int[13];
        gifts[1][0] = Plaster.id;
        gifts[1][1] = (int)GodsWrath.Wrath_x1;
        gifts[1][2] = (int)GodsWrath.Wrath_x2;
        gifts[1][3] = (int)GodsWrath.Wrath_x3;
        gifts[1][4] = Leaf.id;
        gifts[1][5] = (int)GodsWrath.Wrath_x4;
        gifts[1][6] = (int)GodsWrath.Wrath_x5;
        gifts[1][7] = (int)GodsWrath.Wrath_x6;
        gifts[1][8] = MegaHeal.id;
        gifts[1][9] = (int)GodsWrath.Wrath_x7;
        gifts[1][10] = (int)GodsWrath.Wrath_x8;
        gifts[1][11] = (int)GodsWrath.Wrath_x9;
        gifts[1][12] = (int)GodsWrath.Wrath_x10;

        gifts[2] = new int[13];
        gifts[2][0] = Armor.id;
        gifts[2][1] = (int)GodsWrath.Wrath_x1;
        gifts[2][2] = (int)GodsWrath.Wrath_x2;
        gifts[2][3] = (int)GodsWrath.Wrath_x3;
        gifts[2][4] = MegaArmor.id;
        gifts[2][5] = (int)GodsWrath.Wrath_x4;
        gifts[2][6] = (int)GodsWrath.Wrath_x5;
        gifts[2][7] = (int)GodsWrath.Wrath_x6;
        gifts[2][8] = ShieldPlus.id;
        gifts[2][9] = (int)GodsWrath.Wrath_x7;
        gifts[2][10] = (int)GodsWrath.Wrath_x8;
        gifts[2][11] = (int)GodsWrath.Wrath_x9;
        gifts[2][12] = (int)GodsWrath.Wrath_x10;

        gifts[3] = new int[15];
        gifts[3][0] = (int)GiftsMoney.Money_10;
        gifts[3][1] = (int)GodsWrath.Wrath_x1;
        gifts[3][2] = (int)GodsWrath.Wrath_x2;
        gifts[3][3] = (int)GiftsMoney.Money_50;
        gifts[3][4] = (int)GodsWrath.Wrath_x3;
        gifts[3][5] = (int)GodsWrath.Wrath_x4;
        gifts[3][6] = (int)GiftsMoney.Money_100;
        gifts[3][7] = (int)GodsWrath.Wrath_x5;
        gifts[3][8] = (int)GodsWrath.Wrath_x6;
        gifts[3][9] = (int)GiftsMoney.Money_110;
        gifts[3][10] = (int)GodsWrath.Wrath_x7;
        gifts[3][11] = (int)GodsWrath.Wrath_x8;
        gifts[3][12] = (int)GiftsMoney.Money_150;
        gifts[3][13] = (int)GodsWrath.Wrath_x9;
        gifts[3][14] = (int)GodsWrath.Wrath_x10;

        gifts[4] = new int[1];
        gifts[4][0] = 100;
    }

    // Реакция на удар
    public void ReactToHit()
    {
        if (currentHealth > 0)
        {
            currentHealth -= DataPlayer.damageWeapon;
            PlayerController.Message("-" + DataPlayer.damageWeapon + " здоровья");
        }
        if (currentHealth <= 0)
        {
            active = false;
            currentHealth = 0;
            StartCoroutine(Destruction(0.5f, true));
            StartCoroutine(Destruction(1.5f, false));
        }
    }

    private IEnumerator Destruction(float delay, bool destr)
    {
        yield return new WaitForSeconds(delay);
        if (destr) SoundController.ActvSound("destr");

        int negative = 0;
        int gift = 0;
        GetGift(ref negative, ref gift);

        if (negative < 0) SoundController.ActvSound("negative");
        else if (gift > 0) SoundController.ActvSound("gift");

        gameObject.SetActive(false);
    }

    // Получить случайный подарок
    private void GetGift(ref int negative, ref int giftSur)
    {
        int title;
        int[] items = gifts[title = Random.Range(gifts.Length-2, gifts.Length-1)];
        int gift = items[Random.Range(0, items.Length-1)];

        switch (title)
        {
            case (int)TitleGifts.Bullets:
            {
                if (BulletSniperRifle.id == gift && SniperRifle.buy) BulletSniperRifle.SurpriseAdd();
                else if (BulletGun.id == gift) BulletGun.SurpriseAdd();
                else if (BulletAK47.id == gift && AK47.buy) BulletAK47.SurpriseAdd();
                else { SurpriseController.GodsWrath = gift; negative = -1; }
                break;
            }
            case (int)TitleGifts.Health:
            {
                if (Plaster.id == gift) Plaster.SurpriseAdd();
                else if (Leaf.id == gift) Leaf.SurpriseAdd();
                else if (MegaHeal.id == gift) MegaHeal.SurpriseAdd();
                else { SurpriseController.GodsWrath = gift; negative = -1; }
                break;
            }
            case (int)TitleGifts.Protection:
            {
                if (Armor.id == gift) Armor.SurpriseAdd();
                else if (MegaArmor.id == gift) MegaArmor.SurpriseAdd();
                else if (ShieldPlus.id == gift) ShieldPlus.SurpriseAdd();
                else { SurpriseController.GodsWrath = gift; negative = -1; }
                break;
            }
            case (int)TitleGifts.Money:
            {
                switch (gift)
                {
                    case (int)GiftsMoney.Money_10:
                    {
                        DataPlayer.money += (int)GiftsMoney.Money_10;
                        PlayerController.Message("+" + (int)GiftsMoney.Money_10 + "₽");
                        break;
                    }
                    case (int)GiftsMoney.Money_50:
                    {
                        DataPlayer.money += (int)GiftsMoney.Money_50;
                        PlayerController.Message("+" + (int)GiftsMoney.Money_50 + "₽");
                        break;
                    }
                    case (int)GiftsMoney.Money_100:
                    {
                        DataPlayer.money += (int)GiftsMoney.Money_100;
                        PlayerController.Message("+" + (int)GiftsMoney.Money_100 + "₽");
                        break;
                    }
                    case (int)GiftsMoney.Money_110:
                    {
                        DataPlayer.money += (int)GiftsMoney.Money_110;
                        PlayerController.Message("+" + (int)GiftsMoney.Money_110 + "₽");
                        break;
                    }
                    case (int)GiftsMoney.Money_150:
                    {
                        DataPlayer.money += (int)GiftsMoney.Money_150;
                        PlayerController.Message("+" + (int)GiftsMoney.Money_150 + "₽");
                        break;
                    }
                    default: SurpriseController.GodsWrath = gift; negative = -1; break;
                }
                break;
            }
            case (int)TitleGifts.Damage: if (gift == 0) SurpriseController.GodsWrath = gift; negative = -1; break;
        }

        giftSur = (negative < 0 ? 0 : 1);
    }
}
