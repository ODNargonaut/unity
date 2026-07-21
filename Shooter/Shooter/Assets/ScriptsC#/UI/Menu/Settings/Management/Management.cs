using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


enum TitleKeys
{
    W = 0,
    A = 1,
    S = 2,
    D = 3,
    LeftShift = 4,
    Space = 5,
    MouseLeft = 6,
    Mouseright = 7,
    C1 = 8,
    X1 = 9,
    C2 = 10,
    X2 = 11,
    Tab = 12,
    Alpha1 = 13,
    Alpha2 = 14,
    Alpha3 = 15
}

/*
    
    Данный компонент отвевает за регулировку управления в игре
    
*/
public class Management : MonoBehaviour
{
    [SerializeField] private GameObject MessageInput;
    [SerializeField] private Text Key_T;
    [SerializeField] private GameObject warning_T;

    private KeyCode[] byDefault =  // key по умолчанию 
    {
        KeyCode.W, KeyCode.A, KeyCode.S, KeyCode.D, KeyCode.LeftShift, KeyCode.Space, KeyCode.Mouse0,
        KeyCode.Mouse1, KeyCode.C, KeyCode.X, KeyCode.C, KeyCode.X, KeyCode.Tab, KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3
    };

    public static KeyCode[] newKeys = new KeyCode[16];
    public int index = 0;

    private KeyCode newKey;

    private bool activeInput = false;   // Только для этого объекта в сцене
    private static int activeKey = -1;  // Для всех объектов в сцене

    // 
    private void OnGUI()
    {
        if (activeInput)
        {
            Event e = Event.current;
            if (e.isKey)
            {
                newKey = e.keyCode;
                bool clone = false;
                for (int i = 0; i < newKeys.Length; i++)
                {
                    if (newKeys[i] == newKey) clone = true;
                }

                if (!clone)
                {
                    newKeys[index] = newKey;
                    int num = -1;
                    if (newKey == KeyCode.Alpha0) num = 0;
                    if (newKey == KeyCode.Alpha1) num = 1;
                    if (newKey == KeyCode.Alpha2) num = 2;
                    if (newKey == KeyCode.Alpha3) num = 3;
                    if (newKey == KeyCode.Alpha4) num = 4;
                    if (newKey == KeyCode.Alpha5) num = 5;
                    if (newKey == KeyCode.Alpha6) num = 6;
                    if (newKey == KeyCode.Alpha7) num = 7;
                    if (newKey == KeyCode.Alpha8) num = 8;
                    if (newKey == KeyCode.Alpha9) num = 9;

                    if (num != -1) Key_T.text = num + "";
                    else Key_T.text = newKey + "";

                    MessageInput.SetActive(false);
                    activeInput = false;
                    activeKey = -1;
                }
            }
        }
    }

    public void Key_Scroller()
    {
        warning_T.SetActive(true);
    }

    // 
    public void Key_W()
    {
        if (activeKey == -1)
        {
            activeInput = true;
            activeKey = 0;
            Key_T.text = "";
            MessageInput.SetActive(true);
        }
    }

    // 
    public void Key_A()
    {
        if (activeKey == -1)
        {
            activeInput = true;
            activeKey = 1;
            Key_T.text = "";
            MessageInput.SetActive(true);
        }
    }

    // 
    public void Key_S()
    {
        if (activeKey == -1)
        {
            activeInput = true;
            activeKey = 2;
            Key_T.text = "";
            MessageInput.SetActive(true);
        }
    }

    // 
    public void Key_D()
    {
        if (activeKey == -1)
        {
            activeInput = true;
            activeKey = 3;
            Key_T.text = "";
            MessageInput.SetActive(true);
        }
    }

    // 
    public void Key_Shift()
    {
        if (activeKey == -1)
        {
            activeInput = true;
            activeKey = 4;
            Key_T.text = "";
            MessageInput.SetActive(true);
        }
    }

    // 
    public void Key_Space()
    {
        if (activeKey == -1)
        {
            activeInput = true;
            activeKey = 5;
            Key_T.text = "";
            MessageInput.SetActive(true);
        }
    }

    // 
    public void Key_MouseLeft()
    {
        if (activeKey == -1)
        {
            activeInput = true;
            activeKey = 6;
            Key_T.text = "";
            MessageInput.SetActive(true);
        }
    }

    // 
    public void Key_MouseRight()
    {
        if (activeKey == -1)
        {
            activeInput = true;
            activeKey = 7;
            Key_T.text = "";
            MessageInput.SetActive(true);
        }
    }

    // 
    public void Key_C1()
    {
        if (activeKey == -1)
        {
            activeInput = true;
            activeKey = 8;
            Key_T.text = "";
            MessageInput.SetActive(true);
        }
    }

    // 
    public void Key_X1()
    {
        if (activeKey == -1)
        {
            activeInput = true;
            activeKey = 9;
            Key_T.text = "";
            MessageInput.SetActive(true);
        }
    }

    // 
    public void Key_C2()
    {
        if (activeKey == -1)
        {
            activeInput = true;
            activeKey = 10;
            Key_T.text = "";
            MessageInput.SetActive(true);
        }
    }

    // 
    public void Key_X2()
    {
        if (activeKey == -1)
        {
            activeInput = true;
            activeKey = 11;
            Key_T.text = "";
            MessageInput.SetActive(true);
        }
    }

    // 
    public void Key_Tab()
    {
        if (activeKey == -1)
        {
            activeInput = true;
            activeKey = 12;
            Key_T.text = "";
            MessageInput.SetActive(true);
        }
    }

    // 
    public void Key_Alpha1()
    {
        if (activeKey == -1)
        {
            activeInput = true;
            activeKey = 13;
            Key_T.text = "";
            MessageInput.SetActive(true);
        }
    }

    // 
    public void Key_Alpha2()
    {
        if (activeKey == -1)
        {
            activeInput = true;
            activeKey = 14;
            Key_T.text = "";
            MessageInput.SetActive(true);
        }
    }

    // 
    public void Key_Alpha3()
    {
        if (activeKey == -1)
        {
            activeInput = true;
            activeKey = 15;
            Key_T.text = "";
            MessageInput.SetActive(true);
        }
    }
}
