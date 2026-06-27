using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;



public class EnemyNonHostile : MonoBehaviour
{
 public VehicleState state;

    Life _life;

    TimeToInative _timeToinative;

    [SerializeField]
    [Header("Partícula de Explosão desse veículo")]
    GameObject _particle;

    bool deathAction;
    
    GameObject _meshVehicle;

    Collider _collider;

    [Header("É um objeto da missão")]
    [SerializeField]
    bool _isMissionObject;

    [SerializeField]
    [Header("Luz da explosão")]
    GameObject _lightExplosion;



   
      void Awake()
    {
        _meshVehicle = this.gameObject.transform.GetChild(0).gameObject;
        _life = GetComponent<Life>();
        _timeToinative = GetComponent<TimeToInative>(); 
        _collider = GetComponent<Collider>();
    }

    void Start()
    {
         state = VehicleState.Active;
         _particle.SetActive(false);
         deathAction = false;
         _lightExplosion.SetActive(false);
        
    }

        void Update()
    {
        switch(state)
        {
            case VehicleState.Active:
            if(_life.isDead)
            {
                state = VehicleState.Death;
            }
      
            break;

            case VehicleState.Death:
            Death();
            StartCoroutine(_timeToinative.InativeGameObject(5f, this.gameObject));
            break;
        }
    }


    void Death()
    {
         if(!deathAction)
         {
            StartCoroutine(ExplosionLight());
            _meshVehicle.SetActive(false);
             _particle.SetActive(true);
             _collider.enabled = false;
             deathAction = true;

             if(_isMissionObject)
             {
                GameDataManager.Instance.DecreaseTarget(gameObject);
             }
 
         }
        
    }

    public IEnumerator ExplosionLight()
    {
        _lightExplosion.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        _lightExplosion.SetActive(false);
    }


    public enum VehicleState
    {
        Active = 0,
        Death = 1, 
    }
}
