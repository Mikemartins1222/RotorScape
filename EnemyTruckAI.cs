using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTruckAI : MonoBehaviour
{
    public VehicleState state;

    Life _life;

    Waypoints _waypoints;

    TimeToInative _timeToinative;

    [SerializeField]
    [Header("Partícula de Explosão desse veículo")]
    GameObject _particle;

    bool deathAction;
    
    [Header("Mesh do veículo")]
    [SerializeField]
    GameObject _meshVehicle;

    [Header("Setar os passageiros")]
    [SerializeField]
    GameObject[] _passengers;
    
    [SerializeField]
    Transform[] _passengersPosition;

    Collider _collider;

    [SerializeField]
    [Header("Setar a rotação dos objetos")]
    ObjectRotate[] _wheels;

    [Header("Setar o trigger de detecção de câmera")]
    [SerializeField]
    CameraFrustrumTrigger _cameraFrustrumTrigger;

    [Header("Setar o controlador de som do motor")]
    [SerializeField]
    AudioSource _engineVehicle;

    [SerializeField]
    [Header("Luz da explosão")]
    GameObject _lightExplosion;

    [SerializeField]
    [Header("É um objeto da missão?")]
    bool _isMissionObject;

    
    void Awake()
    {
        _life = GetComponent<Life>();
        _waypoints = GetComponent<Waypoints>();
        _timeToinative = GetComponent<TimeToInative>(); 
        _collider = GetComponent<Collider>();
    }
    
    void Start()
    {
         state = VehicleState.Walk;
         _particle.SetActive(false);
         deathAction = false;
         _lightExplosion.SetActive(false);
    }

    void Update()
    {
        
        EngineSound();
        
        for(int i = 0; i < _passengers.Length; i++)
        {
           if(_passengers[i] != null)
           {
                _passengers[i].transform.position = _passengersPosition[i].transform.position;
           }
            
        }
        
        switch(state)
        {
            case VehicleState.Walk:
            if(!_life.isDead)
            {
                var dir  = _waypoints.WalkingBetweenWaypointsWithNoRotation();

                
                for(int i=0; i < _wheels.Length; i++)
                {
                    if(dir.Equals(-1))
                    {
                         if(_wheels[i] != null)
                         {
                            _wheels[i]._rotationSpeed = new(0,0,100);
                         }
                         
                    
                    }
                    else if(dir.Equals(1))
                    {
                        if(_wheels[i] != null)
                        {
                            _wheels[i]._rotationSpeed = new(0,0,-100);
                        }
                        
                      
                    }
                   
                }


                if(dir.Equals(-1))
                {      
                    _meshVehicle.transform.localEulerAngles = new Vector3(0,-180,0);
                }
                else if(dir.Equals(1))
                {
                    _meshVehicle.transform.localEulerAngles = new Vector3(0,0,0);
                }
                
            }
            else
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
             
             for(int i = 0; i < _passengers.Length; i++)
             {
                if(_passengers[i] != null)
                {
                    Destroy(_passengers[i]);
                }
                //Debug.Log("APAGAR SOLDADOS");
                
             }
             
             if(_isMissionObject)
             {
                GameDataManager.Instance.DecreaseTarget(this.gameObject.transform.parent.gameObject);
             }
             
             
             _particle.SetActive(true);
             _meshVehicle.SetActive(false);
             _collider.enabled = false;
             deathAction = true;
         }
    }

    public IEnumerator ExplosionLight()
    {
        _lightExplosion.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        _lightExplosion.SetActive(false);
    }


    public void EngineSound()
    {
        if(_cameraFrustrumTrigger.isInCameraFrustrum )
        {
            _collider.enabled = true;
            if(GameStateManager.Instance.State != GameStateManager.GameState.Pause)
            {
                //if(!_engineVehicle.isPlaying)
               // {
                    //_engineVehicle.Play();
               // }
            }
            else if(GameStateManager.Instance.State == GameStateManager.GameState.Pause)
            {
                // _engineVehicle.Stop();
            }
        }
        else
        {
            _collider.enabled = false;
            //_engineVehicle.Stop();
        }
    }

    public enum VehicleState
    {
        Walk = 1, 
        Death = 2, 
    }


}
