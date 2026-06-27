using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DamageInEnemyTrigger : MonoBehaviour
{
    [Header("Em qual objeto o triggger deve ser ativado?")]
    [SerializeField]
    string[] triggerName; 
    float _damage;
    public UnityEvent unityEvent;

    [Header("Em qual método será desabilitado o projétil")]
    [SerializeField]
    DisableMethod _disableMethod;

    public bool isImpacted;

    [SerializeField]
    [Header("Passar o Damage")]
    DamageObject _damageObject;

    [Header("Marcar se é um míssil perseguidor")]
    public bool isSeekerMissile;




    void Start()
    {
        isImpacted = false;
        _damage = _damageObject.scriptableDamage;
    }

    void IsDisabled()
    {
        if(_disableMethod == DisableMethod.Pooling)
        {
            gameObject.SetActive(false);
        }
        else if(_disableMethod == DisableMethod.Destroy)
        {
            Destroy(gameObject);
        }
    }


    void OnTriggerEnter(Collider other)
    {
        if(other.tag.Equals(triggerName[0]))
        {
            if(other.GetComponent<Life>() != null)
            {
                  other.GetComponent<Life>().DecreaseLife(_damage);
                  isImpacted = true;
            }

            //return;
        }
        else if(other.tag.Equals(triggerName[1]))
        {
                isImpacted = true;
                //return;
        }
        else if(other.tag.Equals(triggerName[2]))
        {
            if(other.GetComponent<DangersTrigger>() != null)
            {       
                  other.GetComponent<DangersTrigger>().enabled = true;
                  isImpacted = true;
            }

            //return;
        }
        else if(other.tag.Equals(triggerName[3]))
        {
            isImpacted = true;
            //return;
        }
        else if(other.tag.Equals(triggerName[4]))
        {
            if(other.GetComponent<PowerUpTrigger>() != null)
            {       
                  other.GetComponent<PowerUpTrigger>().enabled = true;
                  isImpacted = true;
            }

            //return;
        }
        else if(other.tag.Equals(triggerName[5]))
        {
            if(other.GetComponent<AirSupply>() != null)
            {       
                  other.GetComponent<AirSupply>()._isParachuteDamaged = true;
                  isImpacted = true;
            }

            //return;
        }
        else if(other.tag.Equals(triggerName[6]))
        {
            //Corrigir o erro de fora da matriz
            Debug.Log("VERIFICAR SE É MÍSSEL PERSEGUIDOR");
            if(other.GetComponent<EnemySeekerMissile>() != null)
            {       
                  if(other.GetComponent<DamageInPlayerTrigger>() != null)
                  {
                    other.GetComponent<DamageInPlayerTrigger>().isImpacted = true;
                  }
                  
                 isImpacted = true;
            }

            //return;
        }

    }

    enum DisableMethod
    {
        Pooling = 0,
        Destroy =  1
    }
}
