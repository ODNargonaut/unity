using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/*

    Этот класс был создан, чтобы исправить баг!
    Элементы перемещаются каждый раз в родительский 
    дочерний gameObject в иерархии, но если подключить 
    компонент Records.cs к двум дочерним родителям то 
    команда " listStr[i].transform.parent = transform; " 
    перемещала все элементы именно во второй объект вместо 
    первого, поэтому был создан отдельный класс, чтобы предот-
    вратить данный баг (меня это порядко уже надоело испровлять).
 
*/
public class Reset : MonoBehaviour
{
    // Очистить файл
    public void ClearFile()
    {
        Records.ClearFile();
    }
}
