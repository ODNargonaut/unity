using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/*
    
    Данный компонент отвевает за меню в начале игры.
    
*/
public class Menu : MonoBehaviour
{
    [SerializeField] private GameObject lineLR_0;
    [SerializeField] private GameObject lineLR_1;
    [SerializeField] private GameObject lineLR_2;
    [SerializeField] private GameObject lineLR_3;
    [SerializeField] private GameObject lineLR_4;
    [SerializeField] private GameObject lineLR_5;

    [SerializeField] private GameObject lineYes;
    [SerializeField] private GameObject lineNo;

    [SerializeField] private GameObject BlockExit;

    [SerializeField] private GameObject BlockManual_2;
    [SerializeField] private GameObject BlockSettings_3;
    [SerializeField] private GameObject BlockRecords_4;

    [SerializeField] private GameObject posPlayer;

    public static bool btnC = false;
    public static bool btnP = false;
    public static bool btnM = false;
    public static bool btnS = false;
    public static bool btnR = false;
    public static bool btnE = false;

    private int idDescr = 2;
    private int selectedDescription = 2;

    public static bool OpnClsMenu = true;
    public static int counterForBtnsPLayAndConcinue = 1;

    private static bool actvBlockRecords = false;

    private enum Sections
    {
        Continue = 0,
            Play = 1,
          Manual = 2,
        Settings = 3,
         Records = 4,
            Exit = 5
    }

    private enum BlockDescriptions
    {
          Manual = 2,
        Settings = 3,
         Records = 4
    }


    // 
    private void OnGUI()
    {
        if (btnC) { StartCoroutine(BlDescActv(2)); btnC = false; }
        if (btnP) { StartCoroutine(BlDescActv(2)); btnP = false; }
        if (btnM) { StartCoroutine(BlDescActv(2)); btnM = false; }
        if (btnS) { StartCoroutine(BlDescActv(3)); btnS = false; }
        if (btnR) { StartCoroutine(BlDescActv(4)); btnR = false; }
    }

    // 
    private IEnumerator BlDescActv(int s)
    {
        yield return null;
        switch (s)
        {
            case (int)BlockDescriptions.Manual: BlockDescriptActive(true, false, false);  break;
            case (int)BlockDescriptions.Settings: BlockDescriptActive(false, true, false); break;
            case (int)BlockDescriptions.Records: BlockDescriptActive(false, false, true); break;
        }
    }

    // 
    public void SelectedSection(int id)
    {
        SoundController.ActvSound("hoverM");
        switch (id)
        {
            case (int)Sections.Continue:
            {
                idDescr = id;
                lineLR_0.SetActive(false);
                lineLR_2.SetActive(true);
                break;
            }
            case (int)Sections.Play:
            {
                idDescr = id;
                lineLR_1.SetActive(false);
                lineLR_2.SetActive(true);
                break;
            }
            case (int)Sections.Manual:
            {
                idDescr = id;
                lineLR_2.SetActive(false);
                break;
            }
            case (int)Sections.Settings:
            {
                idDescr = id;
                lineLR_3.SetActive(false);
                lineLR_2.SetActive(true);
                break;
            }
            case (int)Sections.Records:
            {
                idDescr = id;
                lineLR_4.SetActive(false);
                lineLR_2.SetActive(true);
                break;
            }
            case (int)Sections.Exit:
            {
                idDescr = id;
                lineLR_5.SetActive(false);
                lineLR_2.SetActive(true);
                break;
            }
        }
    }

    // 
    public void BtnContinue0()
    {
        ClearArrItems();
        btnC = true;
        SaveGame.DataInitialization();

        posPlayer.GetComponent<Transform>().position = new Vector3(DataPlayer.currentPos.x, DataPlayer.currentPos.y, DataPlayer.currentPos.z);

        OpnClsMenu = false;
        EnemyController.stop = false;
        lineLR_0.SetActive(true);
        lineLR_2.SetActive(false);

        BlockExitActive(false);
    }

    // 
    public void BtnPlay1()
    {
        ClearArrItems();
        btnP = true;

        if (MenuController.szdt > 0)
        {
            bool reset;
            PlayerController.ClearFile('g', out reset);
        }
        PlayerController.oneTime = 1;
        DataPlayer.money = DataPlayer.initialMoney;
        WaveMainController.oneTimeW = 1;

        posPlayer.GetComponent<Transform>().position = DataPlayer.posByDefault;

        OpnClsMenu = false;
        EnemyController.stop = false;
        lineLR_1.SetActive(true);
        lineLR_2.SetActive(false);

        BlockExitActive(false);
    }

    // 
    public void BtnManual2()
    {
        ClearArrItems();
        btnM = true;

        BlockExitActive(false);
    }

    // 
    public void BtnSettings3()
    {
        ClearArrItems();
        btnS = true;

        BlockExitActive(false);
    }

    // 
    public void BtnRecords4()
    {
        btnR = true;
        if (!actvBlockRecords)
            Records.actvListRecords = true;
        BlockExitActive(false);
    }

    // 
    public void BtnExit5()
    {
        BlockExitActive(true);
    }

    // 
    public void BtnExitYes()
    {
        Application.Quit();
    }

    // 
    public void BtnExitNo()
    {
        BlockExitActive(false);
    }

    // Убрать выбор с предыдущей секции
    public void PreviousAppointmentsSections(int id)
    {
        switch (id)
        {
            case (int)Sections.Continue:
            {
                lineLR_0.SetActive(true);
                break;
            }
            case (int)Sections.Play:
            {
                lineLR_1.SetActive(true);
                break;
            }
            case (int)Sections.Manual:
            {
                lineLR_2.SetActive(true);
                break;
            }
            case (int)Sections.Settings:
            {
                lineLR_3.SetActive(true);
                break;
            }
            case (int)Sections.Records:
            {
                lineLR_4.SetActive(true);
                break;
            }
            case (int)Sections.Exit:
            {
                lineLR_5.SetActive(true);
                break;
            }
        }
    }

    // 
    public void SelectedYesNo(int id)
    {
        switch (id)
        {
            case 0: lineNo.SetActive(false); break;
            case 1: lineYes.SetActive(false); break;
        }
    }

    //
    public void PreviousAppointmentsYesNo(int id)
    {
        switch (id)
        {
            case 0: lineNo.SetActive(true); break;
            case 1: lineYes.SetActive(true); break;
        }
    }

    // 
    private void BlockDescriptActive(bool m2, bool s3, bool r4)
    {
        actvBlockRecords = r4;
        BlockManual_2.SetActive(m2);
        BlockSettings_3.SetActive(s3);
        BlockRecords_4.SetActive(r4);
    }

    // 
    private void BlockExitActive(bool b)
    {
        BlockExit.SetActive(b);
    }

    // 
    public void ClearArrItems()
    {
        Records.clearArrItems = true;
    }

    // В разработке
    private void SetColor(float r, float g, float b, float a)
    {
        // bk_0.GetComponent<Image>() = new Color(r, g, b, a);
    }
}
