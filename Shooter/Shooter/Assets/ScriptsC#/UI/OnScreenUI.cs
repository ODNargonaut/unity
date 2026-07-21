using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/*

    Данный компонент отвечает за экранный UI игрока
     
*/
public class OnScreenUI : MonoBehaviour
{
    [SerializeField] private GameObject Model_3D_Gun;
    [SerializeField] private GameObject Model_3D_AK47;

    [SerializeField] private GameObject SniperRifle_ID1;
    [SerializeField] private GameObject Gun_ID2;
    [SerializeField] private GameObject AK47_ID3;

    [SerializeField] private GameObject Armor_ID401;
    [SerializeField] private GameObject MegaArmor_ID402;
    [SerializeField] private GameObject ShieldPlus_ID403;

    [SerializeField] private GameObject Plaster_ID301;
    [SerializeField] private GameObject Leaf_ID302;
    [SerializeField] private GameObject MegaHeal_ID303;

    [SerializeField] private Text moneyT;
    [SerializeField] private Text itemHT;
    [SerializeField] private Text itemPT;
    [SerializeField] private Text bulletsT;

    [SerializeField] private Text healT;
    [SerializeField] private Text protectionT;

    [SerializeField] private Text KillZombies;

    private enum ListW
    {
        SniperRifle = 1,
        Gun = 2,
        AK47 = 3
    };


    // 
    private void Update()
    {
        if (!MenuController.menuOpnOrCls)
        {
            PlayerKillZombies();
            PlayerMoney();
            PlayerHeal();
            PlayerProtection();
            PlayerItemsHeal();
            PlayerItemsProtection();
            PlayerSelectedWeapon();
        }
    }

    // 
    private void PlayerKillZombies()
    {
        if (WaveMainController.actvWave)
            KillZombies.text = EnemyController.currentAimKillZombie + "/" + EnemyController.totalAimKillZombieByDefault;
        else
            KillZombies.text = "0/0";
    }

    // 
    private void PlayerMoney()
    {
        moneyT.text = GetComponent<InventoryUI>().decompNumCategories(DataPlayer.money);
    }

    private void PlayerHeal()
    {
        healT.text = DataPlayer.currentHealth + "/" + DataPlayer.totalHealth;
    }

    // 
    private void PlayerProtection()
    {
        protectionT.text = DataPlayer.currentProtection + "/" + DataPlayer.totalProtection;
    }

    // 
    private void PlayerItemsHeal()
    {
        foreach (Healths h in ListHealths.arrHealths)
        {
            if (ListHealths.selectedElem == h.ID)
            {
                itemHT.text = "x" + h.Item;
                PreviousAppointmentsHeal(h.ID);
            }
        }
    }

    // 
    private void PlayerItemsProtection()
    {
        foreach (Protections p in ListProtections.arrProtections)
        {
            if (ListProtections.selectedElem == p.ID)
            {
                itemPT.text = "x" + p.Item;
                PreviousAppointmentsProtection(p.ID);
            }
        }
    }

    // 
    private void PlayerSelectedWeapon()
    {
        foreach (Weapons w in ListWeapons.arrWeapons)
        {
            if (ListWeapons.selectedElem == w.ID && w.Buy)
            {
                ListWeapons.selectedElem = w.ID;
                DataPlayer.damageWeapon = w.Damage;
                bulletsT.text = w.Bullet + "/" + w.Clip;
                PreviousAppointmentsWeapon(w.ID);
            }
        }
    }

    // Убрать выбор с предыдущего оружия
    private void PreviousAppointmentsWeapon(int id)
    {
        if (ListWeapons.selectedElem == SniperRifle.id)
        {
            ListWeapons.selectedElem = id;
            WeaponSetActiv(id);
        }
        else if (ListWeapons.selectedElem == Gun.id)
        {
            ListWeapons.selectedElem = id;
            Model_3D_Gun.SetActive(false);
            WeaponSetActiv(id);
        }
        else if (ListWeapons.selectedElem == AK47.id)
        {
            ListWeapons.selectedElem = id;
            Model_3D_AK47.SetActive(false);
            WeaponSetActiv(id);
        }
    }

    // Для метода PreviousAppointmentsWeapon
    private void WeaponSetActiv(int id)
    {
        if (id == SniperRifle.id)
            SniperRifle_ID1.SetActive(true);
        else
            SniperRifle_ID1.SetActive(false);

        if (id == Gun.id)
        {
            Gun_ID2.SetActive(true);
            Model_3D_Gun.SetActive(true);
        }
        else
        {
            Gun_ID2.SetActive(false);
            Model_3D_Gun.SetActive(false);
        }

        if (id == AK47.id)
        {
            AK47_ID3.SetActive(true);
            Model_3D_AK47.SetActive(true);
        }
        else
        {
            AK47_ID3.SetActive(false);
            Model_3D_AK47.SetActive(false);
        }
    }

    // Убрать выбор с предыдущего элемента защиты
    private void PreviousAppointmentsProtection(int id)
    {
        if (ListProtections.selectedElem == Armor.id)
        {
            ListProtections.selectedElem = id;
            ProtectionSetActiv(id);
        }
        else if (ListProtections.selectedElem == MegaArmor.id)
        {
            ListProtections.selectedElem = id;
            ProtectionSetActiv(id);
        }
        else if (ListProtections.selectedElem == ShieldPlus.id)
        {
            ListProtections.selectedElem = id;
            ProtectionSetActiv(id);
        }
    }

    // Для метода PreviousAppointmentsProtection
    private void ProtectionSetActiv(int id)
    {
        if (id == Armor.id)
            Armor_ID401.SetActive(true);
        else
            Armor_ID401.SetActive(false);

        if (id == MegaArmor.id)
            MegaArmor_ID402.SetActive(true);
        else
            MegaArmor_ID402.SetActive(false);

        if (id == ShieldPlus.id)
            ShieldPlus_ID403.SetActive(true);
        else
            ShieldPlus_ID403.SetActive(false);
    }

    // Убрать выбор с предыдущего элемента исциления
    private void PreviousAppointmentsHeal(int id)
    {
        if (ListHealths.selectedElem == Plaster.id)
        {
            ListHealths.selectedElem = id;
            HealSetActiv(id);
        }
        else if (ListHealths.selectedElem == Leaf.id)
        {
            ListHealths.selectedElem = id;
            HealSetActiv(id);
        }
        else if (ListHealths.selectedElem == MegaHeal.id)
        {
            ListHealths.selectedElem = id;
            HealSetActiv(id);
        }
    }

    // Для метода PreviousAppointmentsHeal
    private void HealSetActiv(int id)
    {
        if (id == Plaster.id)
            Plaster_ID301.SetActive(true);
        else
            Plaster_ID301.SetActive(false);

        if (id == Leaf.id)
            Leaf_ID302.SetActive(true);
        else
            Leaf_ID302.SetActive(false);

        if (id == MegaHeal.id)
            MegaHeal_ID303.SetActive(true);
        else
            MegaHeal_ID303.SetActive(false);
    }
}