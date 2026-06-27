using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThunderWeather : MonoBehaviour
{


    float thunderFrequency;

    int thunderFrequencyValue; 

    bool getTimeThunder; 

    public bool startThunder; 

    public AudioClip[] thunderSound;


    AudioSource thunderPlay; 

    int randomThunderFx; 

    float deltaToThunderSound; 

    bool startCountThunder; 


    public Light thunderLight; 

    float timeToLightThunder;

    

    void Awake()
    {
        thunderPlay = this.gameObject.GetComponent<AudioSource>(); 
    }

    void Start()
    {
        getTimeThunder = true; 
        startCountThunder = false; 
    }


    void Update()
    {

        if(startThunder == true){

            ThunderFx();
        }

    }



    public void ThunderFx(){


        thunderFrequency += Time.deltaTime; 
        

        if (getTimeThunder == true)
        {
        
            thunderFrequencyValue = Random.Range(5,10);  
            randomThunderFx = Random.Range(0,2);  
            getTimeThunder = false; 
        }

        if(thunderFrequencyValue < thunderFrequency )
        {

           thunderLight.intensity = 5f;
            startCountThunder = true; 
            getTimeThunder = true; 
            thunderFrequency = 0; 

        }

            if (thunderLight.intensity == 5f)
            {

                timeToLightThunder += Time.deltaTime;
                var rdTimeLightThunder = Random.Range(0.09f, 1f);

                 if(timeToLightThunder > rdTimeLightThunder)
                 {

                     thunderLight.intensity = 1f;
                     timeToLightThunder = 0; 
                
                 }

            
             
            }
       
       
       
        if (startCountThunder == true)
        {

             deltaToThunderSound += Time.deltaTime; 


           if (deltaToThunderSound > 1f)
           {
                
                 Debug.Log("Sair som!!!");
                 //thunderPlay.clip = thunderSound[randomThunderFx]; 
                 thunderPlay.PlayOneShot(thunderSound[randomThunderFx]);
                 deltaToThunderSound = 0; 
                 startCountThunder = false;

            }

        }



    }
}

