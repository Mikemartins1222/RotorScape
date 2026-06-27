using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStageManager : MonoBehaviour
{
   
   /*------------------------Singleton Design Pattern---------------------------*/
    private static GameStageManager _Instance;
    
    [Header("Setar a temática da fase aqui")]
    public StageType stageType;
    public DayTime dayTime;
    
    
    public static GameStageManager Instance
    {
        get
        {
            _Instance = FindObjectOfType<GameStageManager>();
            return _Instance;

        }

    }
    /*-----------------------------------------------------------------------*/
    public void Awake()
    {
        PlayerPrefs.SetString("CurrentStage", SceneManager.GetActiveScene().name);
    }
  
    public enum StageType
    {
        Desert = 0,
        Urban = 1,
        Snow = 2,
        Jungle = 3, 
        Navy = 4
    }

    public enum DayTime
    {
        Day = 0,
        Night = 1
    }
}
