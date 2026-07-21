using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tank : MonoBehaviour
{
  [SerializeField] private GameObject Explosion;

  public int IDTank = 0;
  public char direction = '-';

  private int ByDefaultHealth = 100;
  public int health { get; set; } = 0;


  // 
  private void Start()
  {
    health = ByDefaultHealth;
  }

  private void Update()
  {
    if (health <= 0)
    {
      Explosion.SetActive(true);
      StartCoroutine(DestructionOfTank());
    }
  }

  private IEnumerator DestructionOfTank()
  {
    yield return new WaitForSeconds(0.6f);
    Destroy(this.gameObject);
  }
}
