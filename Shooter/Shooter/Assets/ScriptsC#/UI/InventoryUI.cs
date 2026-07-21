using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/*

    Данный компонент отвечает за UI инвенторя игрока
     
*/
public class InventoryUI : MonoBehaviour
{
    [SerializeField] private GameObject damageObj;
    [SerializeField] private GameObject healObj;
    [SerializeField] private GameObject protectionObj;
    [SerializeField] private GameObject numOfbulletObj;
    [SerializeField] private GameObject distanceObj;
    [SerializeField] private GameObject rechargeObj;

    [SerializeField] private GameObject improveDamageObj;
    [SerializeField] private GameObject improveDistanceObj;
    [SerializeField] private GameObject improveRechargeObj;

    [SerializeField] private GameObject list_weapons;
    [SerializeField] private GameObject list_bullets;
    [SerializeField] private GameObject list_healths;
    [SerializeField] private GameObject list_protections;

    [SerializeField] private Button btn;

    public Text damage;       // урон
    public Text heal;         // лечение
    public Text protection;   // защита
    public Text numOfBullet;  // кол-во пуль
    public Text distance;     // дистанция выстрела
    public Text recharge;     // время перезарядки
    public Text money;        // стоимость

    public Text improveDamage;    // Улучшить урон
    public Text improveDistance;  // Улучшить дистанцию
    public Text improveRecharge;  // Снизить время перезарядки

    private enum Category
    {
        Bullets = 0,
        Weapons = 1,
        Health = 2,
        Protection = 3
    }

      /* по умолчанию раздел оружия */
    private static int categ = 1;
    private static int selectedCateg = 1;


    // Разложение числа на разряды
    public string decompNumCategories(long nm)
    {
        /* Краткое универсальное решение:
        
          #include <stdlib.h>
          #include <stdio.h>
          #include <string.h>
          #include <math.h>

          #define INITIAL_VALUE 10

          int main(int argc, char *argv[])
          {
            unsigned int ppid = atoi(*++argv), sz = 0, range = INITIAL_VALUE;
            double fppid = 0.0;
            
            while (1)
            {
              sz++;
              if (ppid < range)
              {
                fppid = (float)ppid / range;
                break;
              }
              range *= INITIAL_VALUE;
            }
            char stnum[sz+1];

            int i;
            for (i = 0; i < sz; i++)
            {
              fppid *= INITIAL_VALUE;
              double fract = fppid;
              int whole = (i==sz-1 ? round(fract) : fract);
              stnum[i] = whole+'0';
              fppid -= whole;
            }
            stnum[i] = '\0';
            
            printf("PPID -> num=%d, str=%s\n", (int)ppid, stnum);

            exit(EXIT_SUCCESS);  
          }

        */

        long[] categs = { -1, 0, 1, 2, 3, 4, 5};
        long[] n = { 999, 9999, 99999, 999999, 9999999, 99999999, 999999999 };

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
            if (i == 0 && categs[0] == -1);
            else if (i == 1 && categs[1] == -1) res += " ";
            else if (i == 2 && categs[2] == -1) res += " ";
            else if (i == 3 && categs[3] == -1) res += " ";
            else if ((i == 1 || i == 4) && categs[4] == -1) res += " ";
            else if ((i == 2 || i == 5) && categs[5] == -1) res += " ";
            else if ((i == 3 || i == 6) && categs[6] == -1) res += " ";
            res += stn[i];
        }

        return res;
    }

    // Убрать выбор с предыдущего раздела
    private void PreviousAppointments()
    {
        if (selectedCateg == (int)Category.Bullets)
        {
            selectedCateg = categ;
            list_bullets.SetActive(false);
        }
        else if (selectedCateg == (int)Category.Weapons)
        {
            selectedCateg = categ;
            list_weapons.SetActive(false);
        }
        else if (selectedCateg == (int)Category.Health)
        {
            selectedCateg = categ;
            list_healths.SetActive(false);
        }
        else if (selectedCateg == (int)Category.Protection)
        {
            selectedCateg = categ;
            list_protections.SetActive(false);
        }
    }

    // 
    public void SelectedCateg(int nm)
    {
        categ = nm;

        SoundController.ActvSound("chapter");

        if (selectedCateg == -1) selectedCateg = categ;
        else PreviousAppointments();

        switch (categ)
        {
            case (int)Category.Bullets:
            {
                list_bullets.SetActive(true);
                HidingInfo(true, false, false, true, false, false, false, false, false);
                break;
            }
            case (int)Category.Weapons:
            {
                list_weapons.SetActive(true);
                HidingInfo(true, false, false, true, true, true, true, true, true);
                break;
            }
            case (int)Category.Health:
            {
                list_healths.SetActive(true);
                HidingInfo(false, true, false, false, false, false, false, false, false);
                break;
            }
            case (int)Category.Protection:
            {
                list_protections.SetActive(true);
                HidingInfo(false, false, true, false, false, false, false, false, false);
                break;
            }
        }

        reset();
    }

    // Для метода SelectedCateg()
    private void HidingInfo(bool dam, bool h, bool prot, bool nofb, bool dis, bool r, bool imprDam, bool imprDis, bool imprR)
    {
        damageObj.SetActive(dam);
        healObj.SetActive(h);
        protectionObj.SetActive(prot);
        numOfbulletObj.SetActive(nofb);
        distanceObj.SetActive(dis);
        rechargeObj.SetActive(r);

        improveDamageObj.SetActive(imprDam);
        improveDistanceObj.SetActive(imprDis);
        improveRechargeObj.SetActive(imprR);
    }

    // 
    public void Title(int nm)
    {
        switch(categ)
        {
            case (int)Category.Bullets: GetComponent<ListBullets>().id = nm; break;
            case (int)Category.Weapons:    ListWeapons.id = nm; break;
            case (int)Category.Health:     ListHealths.id = nm; break;
            case (int)Category.Protection: ListProtections.id = nm; break;
        }
    }

    // Информация об
    public void InfoAbout()
    {
        SoundController.ActvSound("hover");
        switch (categ)
        {
            case (int)Category.Bullets: GetComponent<ListBullets>().InfoAboutBullet(damage, numOfBullet, money); break;
            case (int)Category.Weapons: GetComponent<ListWeapons>().InfoAboutWeapon(damage, numOfBullet, distance, recharge, money, improveDamage, improveDistance, improveRecharge); break;
            case (int)Category.Health:  GetComponent<ListHealths>().InfoAboutHeal(heal, money); break;
            case (int)Category.Protection: GetComponent<ListProtections>().InfoAboutProtection(protection, money); break;
        }
    }

    // 
    public void Buy()
    {
        switch (categ)
        {
            case (int)Category.Bullets: 
              GetComponent<ListBullets>().Buy(damage, numOfBullet, money); 
              break;
            case (int)Category.Weapons: 
              GetComponent<ListWeapons>().Buy(damage, numOfBullet, distance, 
                recharge, money, improveDamage, improveDistance,  
                improveRecharge);
              break;
            case (int)Category.Health: 
              GetComponent<ListHealths>().Buy(heal, money); 
              break;
            case (int)Category.Protection: 
              GetComponent<ListProtections>().Buy(protection, money); 
              break;
        }
    }

    // 
    public void Improve()
    {
        GetComponent<ListWeapons>().ImproveWeapon(damage, numOfBullet, distance, recharge, money, improveDamage, improveDistance, improveRecharge);
    }

    //
    private void reset()
    {
                 damage.text = "0";
                   heal.text = "0";
             protection.text = "0";
            numOfBullet.text = "0/0";
               distance.text = "0m";
               recharge.text = "0.0";
                  money.text = "0";

          improveDamage.text = "+0";
        improveDistance.text = "+0";
        improveRecharge.text = "-0.0";
    }
}