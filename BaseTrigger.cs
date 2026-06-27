using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseTrigger : MonoBehaviour
{
    public bool isUnloadHostages = false;
    PlayerHostageList _playerHostageList;
    
    [SerializeField]
    [Header("Tempo para começar a spawnar os reféns")]
    float _timeForStartSpawn = 0; 
    void OnTriggerStay(Collider other)
    {
        if(other.tag.Equals("Player"))
        {
            if(other.GetComponent<PlayerHostageList>() != null)
            {
                _playerHostageList = other.GetComponent<PlayerHostageList>(); 
                _timeForStartSpawn += Time.deltaTime;
                
                if(_timeForStartSpawn > 1f)
                {
                    isUnloadHostages = true;
                    StartCoroutine(_playerHostageList.UnloadHostage());
                    _timeForStartSpawn = 0;
                }

            }
        }
  
    }


        void OnTriggerExit(Collider other)
    {
        if(other.tag.Equals("Player"))
        {
            if(other.GetComponent<PlayerHostageList>() != null)
            {   
                  StopCoroutine("UnloadHostage");
                  _playerHostageList.timeBetweenUnload = 0;
                  _timeForStartSpawn = 0;
                  isUnloadHostages = false;
            }
        }
  
    }
}
