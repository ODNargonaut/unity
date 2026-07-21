using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class TankBullet : MonoBehaviour
{
  private float speed = 0.01f;

  private float maxDistance = 0.5f;
  private float currentDistX = 0.0f;
  private float currentDistY = 0.0f;

  private int NEGATIVE = -1;
  public char direction = '-';

  private int damage = 50;


  // 
  private void Update()
  {
    switch (direction)
    {
      case 'U':
        currentDistY += Time.deltaTime; break;
      case 'L':
        currentDistX += Time.deltaTime * NEGATIVE; break;
      case 'R':
        currentDistX += Time.deltaTime; break;
      case 'D':
        currentDistY += Time.deltaTime * NEGATIVE; break;
    }
    this.transform.position = new Vector2(currentDistX + transform.position.x, transform.position.y + currentDistY);

    if (Math.Abs(currentDistX) >= maxDistance || Math.Abs(currentDistY) >= maxDistance)
    {
      Destroy(this.gameObject);
    }
  }

  // 
  private void OnTriggerEnter2D(Collider2D other)
  {
    Player player = other.GetComponent<Player>();
    Tank tank = other.GetComponent<Tank>();

    if (player is Player)
    {
      Debug.Log("Наемник убит!");
      Destroy(this.gameObject);
    }
    if (tank is Tank && tank.IDTank != TankController.CurrenIDTank)
    {
      tank.health -= damage;
      Destroy(this.gameObject);
    }
    if (other.GetComponent<BlockWall>() is BlockWall)
    {
      other.GetComponent<BlockWall>().health -= damage;
      Destroy(this.gameObject);
    }
  }
}
