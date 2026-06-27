using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIRepairHelicopter : MonoBehaviour
{

    Image image;

    void Awake()
    {
        image = GetComponent<Image>();
    }

    void Start()
    {
         image.enabled = false;
    }
    
    public void OnRepairedUI(bool onRepaired)
    {
        if(onRepaired)
        {
            image.enabled = true;
        } else
        {
            image.enabled = false;
        }
    }
}
