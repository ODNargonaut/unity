using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class FolloCamera : MonoBehaviour
{
  [SerializeField] private Transform Player;

  private Transform selectedObj;

  private float smoothTime = 0.2f;

  private Vector3 _velocity = Vector3.zero;


  // 
  private void LateUpdate()
  {
    // transform.position = new Vector3(player.position.x, player.position.y, transform.position.z);

    // Плавная камера:

    if (TankController.tankActive)
      selectedObj = TankController.TransSelectedTank();
    else
      selectedObj = Player;

    Vector3 targetPosition = new Vector3(selectedObj.position.x, selectedObj.position.y, transform.position.z);
    transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref _velocity, smoothTime);
  }
}
