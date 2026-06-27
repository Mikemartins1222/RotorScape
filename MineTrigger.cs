using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MineTrigger : MonoBehaviour
{
    DangersTrigger _dangersTrigger;
    
    [Header("Em qual objeto o triggger deve ser ativado?")]
    [SerializeField]
    string[] triggerName; 

    void Awake()
    {
        _dangersTrigger = GetComponent<DangersTrigger>();
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player" || other.tag == "Enemy" || other.tag == "Hostage")
        {
            _dangersTrigger.enabled = true;
        }
    }

}
