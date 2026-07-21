using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TankDoor : MonoBehaviour
{
  [SerializeField] private GameObject ThisTank;

  private int ByDefaultIDTank = -1;
  private char ByDefaultDirection = '-';


  // 
  private void Update()
  {
    if (!TankController.tankActive && ThisTank.GetComponent<Tank>().health <= 0)
      JoystickController.tankControlsActv = false;
  }

  // 
  private void MethodByDefault()
  {
    JoystickController.tankControlsActv = false;
    TankController.CurrenIDTank = ByDefaultIDTank;
    TankController.direction = ByDefaultDirection;
  }

  // 
  private void OnTriggerEnter2D(Collider2D other)
  {
    if (other.GetComponent<Player>() is Player)
    {
      JoystickController.tankControlsActv = true;
      TankController.CurrenIDTank = ThisTank.GetComponent<Tank>().IDTank;
      TankController.direction = ThisTank.GetComponent<Tank>().direction;
    }
    if (other.GetComponent<Obstacle>() is Obstacle)
    {
      TankController.obstacleBehind = true;
    }
  }

  // 
  private void OnTriggerExit2D(Collider2D other)
  {
    if (other.GetComponent<Player>() is Player && !TankController.tankActive)
    {
      MethodByDefault();
    }
    if (other.GetComponent<Obstacle>() is Obstacle)
    {
      TankController.obstacleBehind = false;
    }
  }
}
