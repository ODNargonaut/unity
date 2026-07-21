using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/*

    Данный компонент отвечает за подменю в процессе игры
 
*/
public class Submenu : MonoBehaviour
{
    [SerializeField] private GameObject lineLR_0;
    [SerializeField] private GameObject lineLR_1;
    [SerializeField] private GameObject lineLR_2;
    [SerializeField] private GameObject lineLR_3;
    [SerializeField] private GameObject lineLR_5;

    [SerializeField] private GameObject BlockManual_2;
    [SerializeField] private GameObject BlockSettings_3;

    private int idDescr = 2;
    private int selectedDescription = 2;

    public static bool OpnClsSubmenu = false;
    
    private enum Sections
    {
        Continue = 0,
        SaveGame = 1,
          Manual = 2,
        Settings = 3,
            Exit = 5
    }

    private enum BlockDescriptions
    {
        Manual = 2,
        Settings = 3,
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
            case (int)Sections.SaveGame:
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
        OpnClsSubmenu = false;
        lineLR_0.SetActive(true);
        lineLR_2.SetActive(false);

        BlockDescriptActive(true, false);
    }

    // 
    public void BtnSaveGame1()
    {
        SoundController.ActvSound("saveGame");
        SaveGame.SaveData();
    }

    // 
    public void BtnManual2()
    {
        BlockDescriptActive(true, false);
    }

    // 
    public void BtnSettings3()
    {
        BlockDescriptActive(false, true);
    }

    // 
    public void BtnExit5()
    {
        lineLR_5.SetActive(true);

        if (!PlayerController.gameOver)
        {
            /* сброс данных! */

            DataPlayer.ByDefault();

            foreach (Weapons w in ListWeapons.arrWeapons) w.ByDefault();
            foreach (Healths h in ListHealths.arrHealths) h.ByDefault();
            foreach (Protections p in ListProtections.arrProtections) p.ByDefault();

            EnemyController.ByDefault();
            WaveMainController.ByDefault();
        }

        /* Выход в главное меню! */
        MenuController.ExitMainMenu = true;

        GameOverController.deactvGUIGO = true;
        MenuController.menuOpnOrCls = true;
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
            case (int)Sections.SaveGame:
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
            case (int)Sections.Exit:
            {
                lineLR_5.SetActive(true);
                break;
            }
        }
    }

    // 
    private void BlockDescriptActive(bool m2, bool s3)
    {
        BlockManual_2.SetActive(m2);
        BlockSettings_3.SetActive(s3);
    }
}
