using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MechanicTrigger : MonoBehaviour
{
  
   
    public bool isRepairing = false;
    MechanicAI _mechanicAI;
    [Header("Setar o aterramento desse mecânico")]
    public FloorTrigger _floorTrigger;
      
    void Awake()
    {
        _mechanicAI = GetComponent<MechanicAI>();
    }
      void OnTriggerEnter(Collider other)
      {
        if(other.tag.Equals("Player"))
        {
            if(_floorTrigger.isGrounded)
            {
              isRepairing = true;
            }
        }
  
      }
      void OnTriggerExit(Collider other)
      {
        if(other.tag.Equals("Player"))
        {
            isRepairing = false; 
        }
  
      }
}

