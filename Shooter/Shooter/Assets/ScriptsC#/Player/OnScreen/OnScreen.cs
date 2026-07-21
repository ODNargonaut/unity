using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/*

    Данный компонетн отвечает за взаимодействие игрока с экранным GUI
     
*/
public class OnScreen : MonoBehaviour
{
    [SerializeField] private GameObject aim;
    [SerializeField] private GameObject blockSelectedWeapon;

    [SerializeField] private RectTransform blockHeal;
    [SerializeField] private RectTransform blockProtection;

    private static float nW = 0;
    private static float nP = 0;
    private static float nH = 0;

    private static int szW = DataPlayer.purchasedWeapons.Length;
    private static int szP = DataPlayer.itemsProtection.Length;
    private static int szH = DataPlayer.itemsHeal.Length;

    private static float speedMouseScroll = 0.25f;


    // 
    private void Update()
    {
        if (!Inventory.inventoryOpenOrClose && !MenuController.menuOpnOrCls && !PlayerController.gameOver)
        {
            int elem = -1;
            bool actvSound = false;

            aim.SetActive(true);
            blockSelectedWeapon.SetActive(true);
            if (Input.GetKeyUp(KeyCode.X) && DataPlayer.currentProtection < DataPlayer.totalProtection)
            {
                foreach (Protections p in ListProtections.arrProtections)
                {
                    if (ListProtections.selectedElem == p.ID && p.Item > 0)
                    {
                        Recovery(p.Protection, ref DataPlayer.currentProtection, ref DataPlayer.totalProtection, blockProtection);

                        elem = ListProtections.selectedElem;

                        if (elem == Armor.id && Armor.armor > 0) actvSound = true;
                        else if (elem == MegaArmor.id && MegaArmor.megaArmor > 0) actvSound = true;
                        else if (elem == ShieldPlus.id && ShieldPlus.shieldPlus > 0) actvSound = true;

                        p.Item--;
                    }
                }

                SoundAction(actvSound, "protection");
            }

            if (Input.GetKeyUp(KeyCode.C) && DataPlayer.currentHealth < DataPlayer.totalHealth)
            {
                foreach (Healths h in ListHealths.arrHealths)
                {
                    if (ListHealths.selectedElem == h.ID && h.Item > 0)
                    {
                        Recovery(h.Heal, ref DataPlayer.currentHealth, ref DataPlayer.totalHealth, blockHeal);

                        elem = ListHealths.selectedElem;

                        if (elem == Plaster.id && Plaster.plaster > 0) actvSound = true;
                        else if (elem == Leaf.id && Leaf.leaf > 0) actvSound = true;
                        else if (elem == MegaHeal.id && MegaHeal.megaHeal > 0) actvSound = true;

                        h.Item--;
                    }
                }

                SoundAction(actvSound, "heal");
            }
        }
        else
        {
            aim.SetActive(false);
            blockSelectedWeapon.SetActive(false);
        }
    }

    // 
    private void SoundAction(bool actvS, string actn)
    {
        if (actvS)
            SoundController.ActvSound(actn);
        else
            SoundController.ActvSound("itemNone");
    }

    // 
    private void Recovery(float hp, ref float current, ref float total, RectTransform block_HORP)
    {
        float x = block_HORP.transform.position.x;
        float y = block_HORP.transform.position.y;
        float z = block_HORP.transform.position.z;

        if (current < total)
        {
            current += hp;
            float cur = total - hp;  // фиксация урона
            hp = 197.0f - ((cur / total) * 197);  // 197 - ширина шкалы здоровья и брони на GUI OnScreen
            block_HORP.sizeDelta = new Vector2(block_HORP.sizeDelta.x + hp, block_HORP.sizeDelta.y);
            block_HORP.transform.position = new Vector3(x + hp / 2, y, z);
        }

        if (current >= total)
        {
            current = total;
            block_HORP.sizeDelta = new Vector2(197.23f, block_HORP.sizeDelta.y);
            block_HORP.transform.position = new Vector3(138.5f, y, z);
        }
    }

    //
    private void OnGUI()
    {
        if (!Inventory.inventoryOpenOrClose && !MenuController.menuOpnOrCls && !PlayerController.gameOver)
        {
            if (!Input.GetMouseButton(0) && !Input.GetMouseButton(1) && !Input.GetKey(KeyCode.X) && !Input.GetKey(KeyCode.C) && !Input.GetKey(KeyCode.Alpha1) 
            && !Input.GetKey(KeyCode.Alpha2) && !Input.GetKey(KeyCode.Alpha3))
            {
                float scale = -Input.mouseScrollDelta.y * speedMouseScroll;
                float min = 0.0f;
                nW = Mathf.Clamp(nW += scale, min, szW);

                if (Input.mouseScrollDelta.y != 0)
                {
                    if ((int)nW >= 0 && nW < szW)
                    {
                        ListWeapons.selectedElem = DataPlayer.purchasedWeapons[(int)nW];
                    }
                }
            }

            if (Input.GetKeyDown(KeyCode.Alpha1) && Gun.buy)
            {
                if (ListWeapons.selectedElem != Gun.id) 
                    SoundController.ActvSound("whenChoosingN");

                ListWeapons.selectedElem = Gun.id;
            }
            if (Input.GetKeyDown(KeyCode.Alpha2) && AK47.buy)
            {
                if (ListWeapons.selectedElem != AK47.id)
                    SoundController.ActvSound("whenChoosingN");

                ListWeapons.selectedElem = AK47.id;
            }
            if (Input.GetKeyDown(KeyCode.Alpha3) && SniperRifle.buy)
            {
                if (ListWeapons.selectedElem != SniperRifle.id)
                    SoundController.ActvSound("whenChoosingN");

                ListWeapons.selectedElem = SniperRifle.id;
            }


            // ============

            if (Input.GetKey(KeyCode.X))
            {
                float scale = -Input.mouseScrollDelta.y * speedMouseScroll;
                float min = 0.0f;
                nP = Mathf.Clamp(nP += scale, min, szP);

                if (Input.mouseScrollDelta.y != 0)
                {
                    if ((int)nP >= 0 && nP < szP)
                    {
                        ListProtections.selectedElem = DataPlayer.itemsProtection[(int)nP];
                        if ((int)nP > 0) SoundController.ActvSound("whenChoosingClck");
                    }
                }
            }

            // ============

            if (Input.GetKey(KeyCode.C))
            {
                float scale = -Input.mouseScrollDelta.y * speedMouseScroll;
                float min = 0.0f;
                nH = Mathf.Clamp(nH += scale, min, szH);

                if (Input.mouseScrollDelta.y != 0)
                {
                    if ((int)nH >= 0 && nH < szH)
                    {
                        ListHealths.selectedElem = DataPlayer.itemsHeal[(int)nH];
                        if ((int)nH > 0) SoundController.ActvSound("whenChoosingClck");
                    }
                }
            }
        }
    }
}
