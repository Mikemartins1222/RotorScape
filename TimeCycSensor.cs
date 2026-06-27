using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeCycSensor : MonoBehaviour
{
  
 
    void Awake()
    {
        var _dayTime = GameStageManager.Instance.dayTime;
        var _allLightObjects = GameObject.FindGameObjectsWithTag("Light");
        
        if(_dayTime == GameStageManager.DayTime.Day)
        {
            for(int i=0; i < _allLightObjects.Length; i++)
            {
                _allLightObjects[i].SetActive(false);
            }
        }
        else if(_dayTime == GameStageManager.DayTime.Night)
        {
            for(int i=0; i < _allLightObjects.Length; i++)
            {
                _allLightObjects[i].SetActive(true);
            }
        }
            
    }

}
