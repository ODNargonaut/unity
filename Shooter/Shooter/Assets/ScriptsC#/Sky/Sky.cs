using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sky : MonoBehaviour
{
    public Material sky;


    // 
	void Start ()
    {
        RenderSettings.skybox = sky;
	}
	
	// 
	void Update ()
    {
		
	}
}
