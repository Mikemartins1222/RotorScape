using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;



public class UI_Fade : MonoBehaviour
{

    Text text;
    
    [Header("Duração do Tempo de Fade")]
    public float maxTime;

    float fadeTime;
    bool endFading;
    float alphaInterpolation;


    void OnEnable()
    {
        text = GetComponent<Text>();
        text.color = new Color(255, 255, 255, 0);
        
    }

    void Update()
    {

        if(!endFading) {

            FadeFunction();
        }
       
    }


    public void FadeFunction(){

         
        fadeTime += Time.deltaTime; 
       

        if(fadeTime >= 1f && fadeTime < maxTime)
        {

          alphaInterpolation += Time.deltaTime;
          text.color = new Color (255,255,255,alphaInterpolation); 
          
        }

        if(fadeTime > maxTime)
        {

           alphaInterpolation -= Time.deltaTime;
           text.color = new Color (255,255,255,alphaInterpolation); 
         
           
                if(alphaInterpolation <= 0){

                    fadeTime = 0;
                    this.enabled = false;

                }

         }


    }
   
}
