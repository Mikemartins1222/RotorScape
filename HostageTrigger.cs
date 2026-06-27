using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HostageTrigger : MonoBehaviour
{
    HostageAI _hostageAI;

    [Header("Setar o aterramento da prisão desse refém")]
    public FloorTrigger _floorTrigger;

    public bool hostageOnTheWater;

    PlayerHostageList _playerHostageList;

   void Awake()
   {
     if(GameObject.Find("PlayerHelicopterPivot") != null)
     {
        _playerHostageList = GameObject.Find("PlayerHelicopterPivot").GetComponent<PlayerHostageList>();
     }
     
   }
    void OnTriggerStay(Collider other)
    {
        if(other.tag.Equals("Player"))
        {
            if(other.GetComponent<PlayerHostageList>() != null)
            {
                  _hostageAI = GetComponent<HostageAI>();
                  if(_floorTrigger.isGrounded)
                  {
                        if(_hostageAI.state != HostageAI.HostageState.GoToBase)
                        {
                            if(!_playerHostageList.fullHelicopter)
                            {
                                gameObject.tag = "HostageSaved";
                                other.GetComponent<PlayerHostageList>().IncreaseHostage(gameObject);
                                gameObject.SetActive(false);
                            }
                        }
                  }
            
            }
        }
        else if(other.tag.Equals("Base"))
        {
            if(other.GetComponent<BaseHostageList>() != null){
                other.GetComponent<BaseHostageList>().IncreaseHostage(gameObject);
            }
            
        }

        else if(other.tag.Equals("UnderWater"))
        {
            hostageOnTheWater = true;
        }
  
    }
}
