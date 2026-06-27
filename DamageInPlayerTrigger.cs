using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageInPlayerTrigger : MonoBehaviour
{
    [Header("Em qual objeto o triggger deve ser ativado?")]
    [SerializeField]
    string[] triggerName; 
    
    [SerializeField]
    [Header("Quantidade de saúde reduzida")]
    float _damage;

    public bool isImpacted; 

    [SerializeField]
    [Header("Passar o Damage")]
    DamageObject _damageObject;

    [Header("Marcar se é um míssil perseguidor")]
    [SerializeField]
    bool _isSeekerMissile;

    void OnEnable()
    {
        isImpacted = false;
        _damage = _damageObject.scriptableDamage;
    }


    void OnTriggerEnter(Collider other)
    {
        if(other.tag.Equals(triggerName[0]))
        {
            if(other.GetComponent<PlayerLife>() != null)
            {
                  other.GetComponent<PlayerLife>().DecreaseLife(_damage);
                  isImpacted = true;
            }
        }
        else if(other.tag.Equals(triggerName[1]))
        {
                  other.GetComponent<Life>().DecreaseLife(_damage);
                  isImpacted = true;
                      
        }
         else if(other.tag.Equals(triggerName[2]))
        {
            if(other.GetComponent<DangersTrigger>() != null)
            {       
                  other.GetComponent<DangersTrigger>().enabled = true;
            }
        }

        else if(other.tag.Equals(triggerName[3]))
        {
            isImpacted = true;
        }
        else if(other.tag.Equals(triggerName[4]))
        {
            isImpacted = true;
        }
        
        else if(other.tag.Equals(triggerName[5]))
        {
              if(other.GetComponent<Life>().npcType == Life.NPCType.Construction)
              {
                  other.GetComponent<Life>().DecreaseLife(_damage);
                  isImpacted = true;
              }            
        }
        else if(other.tag.Equals(triggerName[6]))
        {
            if(other.GetComponent<AirSupply>() != null)
            {       
                  other.GetComponent<AirSupply>()._isParachuteDamaged = true;
                  isImpacted = true;
            }          
        }
        else if(other.tag.Equals("Flare"))
        {
           
            if(_isSeekerMissile)
            {
                
                isImpacted = true;
            }
        }
  
    }
}
