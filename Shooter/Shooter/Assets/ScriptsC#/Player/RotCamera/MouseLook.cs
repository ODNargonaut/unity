using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;


/*

    Данный компонетн используется для управления камеры игрока
     
*/
public class MouseLook : MonoBehaviour
{
    private float horRot = 3.0f;
    private float verRot = 3.0f;

    private float minVerRot = -60;
    private float maxVerRot = 40;

    private float rotX = 0;

    public enum RotationAxes
    {
        MouseX = 1,
        MouseY = 2
    }
    public RotationAxes axes;

    public bool inventOpnOrCls = false;
    private int nInv = 0;

    private float m_fv;
    private float camRot = 1.0f;
    private float previousNum;
    private float n = 0.2f;


    // 
    void Start ()
    {
        m_fv = 60.0f;
        previousNum = m_fv;

        Rigidbody body = GetComponent<Rigidbody>();
        if (body != null)
            body.freezeRotation = true;
    }

    // 
    private void OnGUI()
    {
       if (!MenuController.menuOpnOrCls && !PlayerController.gameOver)
        {
            if (!inventOpnOrCls && nInv == 0)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                nInv = 1;
            }
            else if (inventOpnOrCls && nInv == 1)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                nInv = 0;
            }

            if (!inventOpnOrCls)
            {
                if (Input.GetMouseButtonDown(1))
                    SoundController.ActvSound("aim", ListWeapons.selectedElem);
                
                if (Input.GetMouseButton(1))
                {
                    float scale = -Input.mouseScrollDelta.y * 0.9f;
                    float min = 9.0f;
                    float max = 60.0f;
                    m_fv = Mathf.Clamp(m_fv += scale, min, max);
                    if (m_fv < previousNum)
                    {
                        camRot += n;
                        previousNum = m_fv;
                    }
                    else if (m_fv > previousNum)
                    {
                        camRot -= n;
                        previousNum = m_fv;
                    }
                }
                else if (Input.GetMouseButtonUp(1))
                {
                    m_fv = 60.0f;
                    previousNum = m_fv;
                    camRot = 1.0f;
                    SoundController.ActvSound("aim", ListWeapons.selectedElem);
                }
            }
        }
    }

    // 
    void Update ()
    {
        if (!inventOpnOrCls && !MenuController.menuOpnOrCls && !PlayerController.gameOver)
        {
            Camera.main.fieldOfView = m_fv;
            if (axes == RotationAxes.MouseX)
            {
                transform.Rotate(0, Input.GetAxis("Mouse X") / camRot * horRot, 0);
            }
            else if (axes == RotationAxes.MouseY)
            {
                rotX -= Input.GetAxis("Mouse Y") / camRot * verRot;
                rotX = Mathf.Clamp(rotX, minVerRot, maxVerRot);

                transform.localEulerAngles = new Vector3(rotX, transform.localEulerAngles.y, 0);
            }
        }
    }
}
