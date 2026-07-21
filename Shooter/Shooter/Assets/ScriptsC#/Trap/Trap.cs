using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/*

    Данный компонетн отвечает за ловушками
     
*/
public class Trap : MonoBehaviour
{
    [SerializeField] private GameObject player;

    public RectTransform blockHeal;
    public RectTransform blockProtection;

    public Text healT;
    public Text protectionT;

    public int id = 0;

    private static float TrapDamage = 50.0f;

    public bool active = false;


    // Ловушка зобор
    private void OnTriggerEnter(Collider other)
    {
        if (player.GetComponent<CharacterController>() && active)
        {
            PlayerController.CheckingIndicators(ref protectionT, ref blockProtection, ref healT, ref blockHeal, TrapDamage);
        }
    }
}
