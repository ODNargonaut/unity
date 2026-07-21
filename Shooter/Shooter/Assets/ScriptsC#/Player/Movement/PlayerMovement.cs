using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;


/*

    Данный компонетн используется для движения игрока
     
*/
public class PlayerMovement : MonoBehaviour
{
    private CharacterController charControl;

    private float speed = 0.83f;

    private float moveX;
    private float moveZ;

             /* Прыжок */
    private float jumpSpeed = 2.5f;
    private float terminalVelocity = -10.0f;
    private float minFall = -1.5f;
    private float _verSpeed;
    private float gravity = -9.8f;
    private bool actvJump = false;


    // 
    void Start()
    {
        charControl = GetComponent<CharacterController>();
        _verSpeed = minFall;
    }

    // 
    void Update()
    {
        if (!MenuController.menuOpnOrCls && !PlayerController.gameOver)
        {
            if (Input.GetKey(KeyCode.LeftShift)) speed = 1.3f;
            else if (Input.GetKeyUp(KeyCode.LeftShift)) speed = 0.83f;

            moveX = Input.GetAxis("Horizontal") * speed;
            moveZ = Input.GetAxis("Vertical") * speed;


            Vector3 movement = new Vector3(moveX, 0, moveZ);
            movement = Vector3.ClampMagnitude(movement, speed);

            if (charControl.isGrounded)
            {
                if (Input.GetButtonDown("Jump"))
                {
                    _verSpeed = jumpSpeed;
                    actvJump = true;
                }
                else
                {
                    _verSpeed = minFall;
                    if (actvJump)
                    {
                        SoundController.ActvSound("jump");
                        actvJump = false;
                    }
                }
            }
            else
            {
                _verSpeed += gravity * 1.5f * Time.deltaTime;
                if (_verSpeed < terminalVelocity)
                    _verSpeed = terminalVelocity;
            }

            movement.y = _verSpeed;

            movement *= Time.deltaTime / 0.09f;
            movement = transform.TransformDirection(movement);
            charControl.Move(movement);  // Для перемещения компонента

            DataPlayer.currentPos.x = GetComponent<Transform>().position.x;
            DataPlayer.currentPos.z = GetComponent<Transform>().position.z;
        }
    }
}
