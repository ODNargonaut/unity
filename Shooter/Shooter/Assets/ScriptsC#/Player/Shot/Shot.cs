using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;


/*

    Данный компонетн отвечает за выстрелы 
     
*/
public class Shot : MonoBehaviour
{
    [SerializeField] private GameObject bulletsImg;
    [SerializeField] private GameObject rechargeImg;

    private Camera cameraHero;

    private int idW;

    private int numBulletsInWeapon = 0;
    private bool numberBulletsAtTime = false;
    private int numClipInWeapon = 0;

    private float shotDistance = 50.0f;

    private bool shotBullet = false;
    private float delay = 0.0f;
    private float delayByDefault = 0.01f;

    private bool reloading = false;  // перезарядка
    private float timerReloading = 0.0f;
    private float timerReloadingByDefault = 10.0f;

    private bool gotZ = false;
    private bool gotS = false;

    // 
    void Start ()
    {
        cameraHero = GetComponent<Camera>();
    }

    // 
    void Update ()
    {
        if (!Inventory.inventoryOpenOrClose && !MenuController.menuOpnOrCls && !PlayerController.gameOver)
        {
            foreach (Weapons w in ListWeapons.arrWeapons)
            {
                if (ListWeapons.selectedElem == w.ID)
                {
                    idW = w.ID;
                    numBulletsInWeapon  = w.Bullet;
                    numClipInWeapon     = w.Clip;
                    numberBulletsAtTime = w.numBulletsAtTime;
                    delayByDefault      = w.delayBetweenShots;
                    shotDistance        = w.Distance;
                    timerReloadingByDefault = w.Recharge;
                }
            }

            if ((Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject() || 
                 Input.GetMouseButton(0) && numberBulletsAtTime) && numBulletsInWeapon >= 0)
            {
                shotBullet = true;
            }

            if (delay <= 0.0f && numBulletsInWeapon > 0 && shotBullet)
            {
                Vector3 point = new Vector3(cameraHero.pixelWidth / 2, cameraHero.pixelHeight / 2, 0);
                Ray ray = cameraHero.ScreenPointToRay(point);
                RaycastHit hit;
                if (Physics.SphereCast(ray, 0.0f, out hit))
                {
                    if (hit.distance < shotDistance)
                    {
                        GameObject hitObject = hit.transform.gameObject;
                        Enemie enemie = hitObject.GetComponent<Enemie>();
                        Surprise surprise = hitObject.GetComponent<Surprise>();

                        if (enemie != null) { enemie.ReactToHit(); gotZ = true; }
                        if (surprise != null && surprise.active) { surprise.ReactToHit(); gotS = true; }

                        CreateBullet();
                    }
                    else CreateBullet();
                }
                else CreateBullet();
                delay = delayByDefault;
                SoundController.ActvSound("shot", idW);
            }
            else if (delay <= 0.0f && numBulletsInWeapon == 0 && shotBullet)
            {
                SoundController.ActvSound("bulletNone", idW);
                delay = delayByDefault;
            }

            DelayBetweenShots();

            if (Input.GetKeyDown(KeyCode.R) && !reloading && (numBulletsInWeapon >= 0 && numClipInWeapon > 0) )
            {
                RechargeImg(false, true);
                if (!reloading) SoundController.ActvSound("recharge", idW);

                reloading = true;
                if (timerReloading <= 0.0f) timerReloading = timerReloadingByDefault;
            }
            if (TimerRecharge() && reloading)
            {
                foreach (Weapons w in ListWeapons.arrWeapons)
                {
                    if (ListWeapons.selectedElem == w.ID && w.Buy) ReloadingWeapons(w);
                }
                reloading = false;
                RechargeImg(true, false);
            }
        }
    }

    // Для условия Input.GetKeyDown(KeyCode.R) == true
    private void RechargeImg(bool BImg, bool Rimg)
    {
        bulletsImg.SetActive(BImg);
        rechargeImg.SetActive(Rimg);
    }

    // 
    private void DelayBetweenShots()
    {
        if (shotBullet && delay > 0.0f)
            delay -= Time.deltaTime;

        if (shotBullet && delay <= 2.1f)
        {
            if (gotZ && idW == SniperRifle.id) Got("hitReward");
            if (gotS && idW == SniperRifle.id) Got("surpriseDamage");
        }

        if (delay <= 0.0f && shotBullet)
        {
            shotBullet = false;
            if (gotZ && idW != SniperRifle.id) Got("hitReward");
            if (gotS && idW != SniperRifle.id) Got("surpriseDamage");
        }
    }

    // 
    private void Got(string action)
    {
        SoundController.ActvSound(action);
        gotZ = false;
        gotS = false;
    }

    // 
    private bool TimerRecharge()
    {
        if (reloading && timerReloading > 0.0f)
            timerReloading -= Time.deltaTime;

        return (timerReloading <= 0.0f ? true : false);
    }

    // 
    private void CreateBullet()
    {
        foreach (Weapons w in ListWeapons.arrWeapons)
        {
            if (ListWeapons.selectedElem == w.ID && w.Buy)
            {
                if (w.Bullet > 0) w.Bullet--;
                else w.Bullet = 0;
            }
        }
    }

    // 
    private void ReloadingWeapons(Weapons w)
    {
        if (w.Bullet >= 0 && w.Clip > 0)
        {
            for (int i = 0; i < 1; i++)
            {
                w.Bullet = w.currentMaxNumBullets();
                w.Clip--;
            }
        }
    }
}
