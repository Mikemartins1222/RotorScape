using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss1AI : MonoBehaviour
{
    public VehicleState state;

    Life _life;

    Waypoints _waypoints;

    TimeToInative _timeToinative;

    [SerializeField]
    [Header("Partícula de Explosão desse veículo")]
    GameObject[] _particle;

    bool deathAction;
    
    GameObject _meshVehicle;

    Collider _collider;


    [SerializeField]
    [Header("Tempo para trocar de estado")]
    float _time;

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
    [Header("Passar o GameObject Pai")]
    GameObject _bossGameObject;

    [Header("Transição para troca de agressividade")]
    [SerializeField]
    float[] _agressiveLife;

    [Header("Partícula de fumaça")]
    [SerializeField]
    GameObject[] _smokeParticle;

    int _explosionIndex;

    
    
    void Awake()
    {
        
        _meshVehicle = this.gameObject.transform.GetChild(0).gameObject;
        _life = GetComponent<Life>();
        _waypoints = GetComponent<Waypoints>();
        _timeToinative = GetComponent<TimeToInative>(); 
        _collider = GetComponent<Collider>();
        
    }
    
    void Start()
    {
        _smokeParticle[0].SetActive(false);
        _smokeParticle[1].SetActive(false);
        state = VehicleState.Walk;
         StartCoroutine(ChangeNewState(_time));
         
         for(int i = 0; i < _particle.Length; i++)
         {
            _particle[i].SetActive(false);
         }
         
         
         
         deathAction = false;
         _lightExplosion.SetActive(false);
    }

    

    void Update()
    {
        EngineSound();
        
        switch(state)
        {
            case VehicleState.Attack:
            if(!_life.isDead)
            {
               
               //Fazer o feedback da fumaça
                if(_life.life > _agressiveLife[1])
                 {
                     Debug.Log("A VIDA DO TREM ESTÁ ALTA");
                 }
                 
                 else if(_life.life <= _agressiveLife[1] && _life.life > _agressiveLife[2])
                 {
                           
                      if(!_smokeParticle[0].activeInHierarchy)
                      {
                            _smokeParticle[0].SetActive(true);
                      }
                            
                            
                 }
                 else if(_life.life <= _agressiveLife[2] && _life.life > 0)
                 {
    
                      if(!_smokeParticle[1].activeInHierarchy)
                      {
                            _smokeParticle[1].SetActive(true);
                      }   

                 }
               
               for(int i=0; i < _wheels.Length; i++)
               {
                 _wheels[i]._rotationSpeed = new(0,0,0);
               }
            }
            else
            {
                state = VehicleState.Death;
            }
            break;
            
            case VehicleState.Walk:
            if(!_life.isDead)
            {
                
                //Fazer o feedback da fumaça
                
                var dir  = _waypoints.WalkingBetweenWaypointsWithNoRotation();
                for(int i=0; i < _wheels.Length; i++)
                {
                    if(dir.Equals(-1))
                    {
                         _wheels[i]._rotationSpeed = new(0,0,100);
                    }
                    else if(dir.Equals(1))
                    {
                        _wheels[i]._rotationSpeed = new(0,0,-100);
                    }
                   
                }
                
            }
            else
            {
                state = VehicleState.Death;
            }
           
            
            break;
           
            case VehicleState.Death:
            Death();
            StartCoroutine(_timeToinative.InativeGameObject(5f, transform.parent.gameObject));
            break;
        }
    }

    

    void Death()
    {
         if(!deathAction)
         {
             StartCoroutine(ExplosionLight());
             StartCoroutine(ExplosionSequence());
             //_meshVehicle.SetActive(false);
             _collider.enabled = false;
             deathAction = true;
             GameDataManager.Instance.DecreaseTarget(_bossGameObject);
         }
        
    }

    public IEnumerator ExplosionLight()
    {
        _lightExplosion.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        _lightExplosion.SetActive(false);
    }

    public IEnumerator ExplosionSequence()
    {
         
          _particle[0].SetActive(true);
         yield return new WaitForSeconds(0.2f);
          _particle[1].SetActive(true);
         yield return new WaitForSeconds(0.2f);
          _particle[2].SetActive(true);
         yield return new WaitForSeconds(0.2f);
         _meshVehicle.SetActive(false);
         // _particle[3].SetActive(false);
         //yield return new WaitForSeconds(0.5f);
    }

    public void EngineSound()
    {
        if(_cameraFrustrumTrigger.isInCameraFrustrum)
        {
            if(GameStateManager.Instance.State != GameStateManager.GameState.Pause)
            {
                if(!_engineVehicle.isPlaying)
                {
                    _engineVehicle.Play();
                }
            }
            else if(GameStateManager.Instance.State == GameStateManager.GameState.Pause)
            {
                 _engineVehicle.Stop();
            }
            
        }
        else
        {
            _engineVehicle.Stop();
        }
    }

    public enum VehicleState
    {
        Attack = 0,
        Walk = 1, 
        Death = 2, 
    }

    public IEnumerator ChangeNewState(float time)
    {
        while(!_life.isDead)
        {
            yield return new WaitForSeconds(time);

            if(_cameraFrustrumTrigger.isInCameraFrustrum)
            {
                    if(!_life.isDead)
                    {
                        
                        state = VehicleState.Attack;
                    }
            }
            else if(!_cameraFrustrumTrigger.isInCameraFrustrum)
            {
                 if(!_life.isDead)
                    {
                         
                         state = VehicleState.Walk;
                    }
            }

             yield return new WaitForSeconds(0.5f);
            state = VehicleState.Walk;
        }
    }
}
