using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameDataManager : MonoBehaviour
{
   
   /*------------------------Singleton Design Pattern---------------------------*/
    private static GameDataManager _Instance;
    
    
    [Header("Quantidade mínima de refém salvo")]
    public int minHostageSaves;

    [SerializeField]
    [Header("Quantidade total de reféns no level")]
    public int hostagesInStage;

    [Header("Lista de alvos a serem abatidos")]
    public List<GameObject> missionTargets; 

    public delegate void OnPlayerLifeCounterChange(int life);
    public OnPlayerLifeCounterChange onPlayerLifeCounterChange;

    public delegate void OnHostageStageCounter(int life);
    public OnHostageStageCounter onHostageStageCounter;

    public delegate void OnTargetsCounter();
    public OnTargetsCounter onTargetsCounter;

    public int tempLife;

    public static GameDataManager Instance
    {
        get
        {
            _Instance = FindObjectOfType<GameDataManager>();
            return _Instance;

        }

    }
    /*-----------------------------------------------------------------------*/
    
    void Start()
    {
        if(PlayerPrefs.GetInt("PlayerLifes") <= 0)
        {
            PlayerPrefs.SetInt("PlayerLifes", 10);
        }
        
        tempLife = PlayerPrefs.GetInt("PlayerLifes");
        onPlayerLifeCounterChange?.Invoke(PlayerPrefs.GetInt("PlayerLifes"));
        onHostageStageCounter?.Invoke(hostagesInStage);

        if(onPlayerLifeCounterChange != null)
        {
             onPlayerLifeCounterChange?.Invoke(PlayerPrefs.GetInt("PlayerLifes"));
        }
    }

    public void DecreaseTarget(GameObject gameObject)
    {
        //Verificar error array.dissapear
        missionTargets.Remove(gameObject);
        if(onTargetsCounter != null)
        {
            onTargetsCounter?.Invoke();
        }
    }
    
    public void DecreaseHostageCounter()
    {
        hostagesInStage --;
        
        if(onHostageStageCounter != null)
        {
            onHostageStageCounter?.Invoke(hostagesInStage);
        }
    }

    public void DecreaseLifeCounter()
    {      
        var lifes = PlayerPrefs.GetInt("PlayerLifes");
        lifes--;
        
        if(lifes < 0)
        {
            lifes = 0;
        }
        
        PlayerPrefs.SetInt("PlayerLifes", lifes);
        
        if(onPlayerLifeCounterChange != null)
        {
             onPlayerLifeCounterChange?.Invoke(PlayerPrefs.GetInt("PlayerLifes"));
        }
       
    }

    public void IncreaseLifeCounter()
    {
        //var lifes = PlayerPrefs.GetInt("PlayerLifes");
        //lifes++;

        tempLife = PlayerPrefs.GetInt("PlayerLifes");
        tempLife++;
        //PlayerPrefs.SetInt("PlayerLifes", lifes);
        
        if(onPlayerLifeCounterChange != null)
        {
             onPlayerLifeCounterChange?.Invoke(tempLife);
        }
    }
  
}
