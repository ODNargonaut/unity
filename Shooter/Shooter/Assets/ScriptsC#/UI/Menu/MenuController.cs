using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [SerializeField] private GameObject lineLR_2;
    [SerializeField] private GameObject BlockManual_2;

    [SerializeField] private GameObject Sub_lineLR_2;

    [SerializeField] private GameObject GUI_Inv_and_OnScr;
    [SerializeField] private GameObject GUI_Menu;
    [SerializeField] private GameObject GUI_Submenu;
    [SerializeField] private GameObject BlockLoading;

    [SerializeField] private Text TitleLoading;
    [SerializeField] private Text ProcessLoading;

    [SerializeField] private GameObject btnCountinue;
    [SerializeField] private GameObject btnPlayText_1;
    [SerializeField] private GameObject btnPlayText_2;

    public static bool menuOpnOrCls = true; 
    private int nMenu = 0;

    private int counterMenu = 1;

    private bool activeLoading = true;
    private float loading = 0;
    private float delayLoad = 2.5f;

    public static bool GUISubmenu = false;
    public static bool ExitMainMenu = false;

    public static long szdt = 0;


    // 
    private void Start()
    {
        lineLR_2.SetActive(false);
        BlockManual_2.SetActive(true);


        PlayerController.OutputData('g', SaveGame.DFile(), out szdt);
        if (szdt > 0)
        {
            btnCountinue.SetActive(true);
            btnPlayText_1.SetActive(false);
            btnPlayText_2.SetActive(true);
        }
    }

    // 
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !menuOpnOrCls && !activeLoading && !WaveMainController.showBlockWave)
        {
            menuOpnOrCls = true;
            Submenu.OpnClsSubmenu = true;

            EnemyController.PauseSoundVoice();

            GUI_Submenu.SetActive(true);
            Sub_lineLR_2.SetActive(false);
        }
        else if ((Input.GetKeyDown(KeyCode.Escape) || !Submenu.OpnClsSubmenu) && menuOpnOrCls && !activeLoading)
        {
            menuOpnOrCls = false;
            Submenu.OpnClsSubmenu = false;

            EnemyController.PlaySoundVoice();

            GUI_Submenu.SetActive(false);
        }

        if (!menuOpnOrCls && nMenu == 0)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            nMenu = 1;
        }
        else if (menuOpnOrCls && nMenu == 1)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            nMenu = 0;
        }


        if (Menu.OpnClsMenu && Menu.counterForBtnsPLayAndConcinue == 1)
        {
            PlayerController.OutputData('g', SaveGame.DFile(), out szdt);
            if (szdt > 0)
                CellWithSaving(true, false, true);
            else
                CellWithSaving(false, true, false);
            Menu.counterForBtnsPLayAndConcinue = 0;
        }

        if (!Menu.OpnClsMenu && counterMenu == 1)
        {
            GUI_Menu.SetActive(false);
            StartCoroutine(Loading(false, true, true, false, 0));
            PlayerController.gameOver = false;
        }


        if (ExitMainMenu)
        {
            ExitMainMenu = false;
            Submenu.OpnClsSubmenu = false;
            Menu.OpnClsMenu = true;
            GUI_Submenu.SetActive(false);
            StartCoroutine(Loading(true, false, false, true, 1, true));
        }
    }

    // 
    public IEnumerator Loading(bool actvLoad, bool process, bool GUIInvAndOnScr, bool MCntrOpnOrCls, int c, bool menu=false)
    {
        BlockLoading.SetActive(true);
        if (process)
        {
            TitleLoading.text = "Идет загрузка игры...";
            loading += 2.0f * Time.deltaTime / 0.09f;
            if (loading >= 100) loading = 100;
            ProcessLoading.text = (int)loading + "%";
        }
        else
        {
            TitleLoading.text = "     Загрузка...     ";
        }
        yield return new WaitForSeconds(delayLoad);

        counterMenu = c;
        loading = 0;
        ProcessLoading.text = "";

        BlockLoading.SetActive(false);
        if (menu)
        {
            GUI_Menu.SetActive(true);
            Menu.counterForBtnsPLayAndConcinue = 1;
        }
        GUI_Inv_and_OnScr.SetActive(GUIInvAndOnScr);
        menuOpnOrCls = MCntrOpnOrCls;
        activeLoading = actvLoad;
    }

    // 
    private void CellWithSaving(bool btnC, bool t_1, bool t_2)
    {
        btnCountinue.SetActive(btnC);
        btnPlayText_1.SetActive(t_1);
        btnPlayText_2.SetActive(t_2);
    }
}
