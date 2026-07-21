using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockWall : MonoBehaviour
{
  public bool impenetrable = true;
  private int ByDefaultHealth = 200;
  public int health { get; set; } = 0;


  // 
  private void Start()
  {
    health = ByDefaultHealth;
  }

  // 
  private void Update()
  {
    if (health <= 0 && impenetrable)
      Destroy(this.gameObject);
  }
}
