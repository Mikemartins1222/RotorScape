using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NotLanding : MonoBehaviour
{
    [Header("Em qual objeto o triggger deve ser ativado?")]
    [SerializeField]
    string triggerName; 
    
    [SerializeField]
    [Header("Quantidade de saúde reduzida")]
    float _damage;

    Collider[] _triggerCollider;

    void Awake()
    {
        _triggerCollider = GetComponents<Collider>();
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.tag.Equals(triggerName))
        {
            
            if(other.GetComponent<PlayerLife>().isDeath != true)
            {
               
                if(other.GetComponent<PlayerMove>() != null)
                {
                    _triggerCollider[1].enabled = false;
                    other.GetComponent<PlayerMove>().DamageFeedback();
                }

            }
            
            if(other.GetComponent<PlayerLife>() != null)
            {
                
                
                other.GetComponent<PlayerLife>().DecreaseLife(_damage);
                _triggerCollider[1].enabled = true;
                
                         
            }
            
        }
    }

    void OnTriggerExit(Collider other)
    {

    }
}
