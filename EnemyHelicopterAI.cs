using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHelicopterAI : MonoBehaviour
{
    public VehicleState state;

    Life _life;

    Follow _followTarget;

    TimeToInative _timeToinative;

    [SerializeField]
    [Header("Partícula de Explosão desse veículo")]
    GameObject _particle;

    [SerializeField]
    bool deathAction, _deathFinalImpact, _disableNotLanding;
    
    GameObject _meshVehicle;

    Collider _collider;

    [SerializeField]
    [Header("Passar aqui o sensor de ângulos do helicóptero")]
    GetAngle _getAngle;

    [SerializeField]
    [Header("Passar aqui o instancador de tiros")]
    GameObject[] _gunController;

    PlayerMove _playerMove;

    ObjectRotate _objectRotate;

    [Header("Passar aqui o detector de colisão e dano")]
    [SerializeField]
    GameObject _notLandingTrigger;

    [Header("Partícula de fumaça")]
    [SerializeField]
    GameObject _smokeParticle;

    [Header("Setar o trigger de detecção de câmera")]
    [SerializeField]
    CameraFrustrumTrigger _cameraFrustrumTrigger;

    [Header("Setar o controlador de som do motor")]
    [SerializeField]
    AudioSource _engineVehicle;

    [Header("Velocidade da queda")]
    [SerializeField]
    float _speedGravity;

    
    
    void Awake()
    {
        _objectRotate = GetComponent<ObjectRotate>();
        _followTarget = GetComponent<Follow>();
        _playerMove = GameObject.Find("PlayerHelicopterPivot").GetComponent<PlayerMove>();
        _meshVehicle = this.gameObject.transform.GetChild(0).gameObject;
        _life = GetComponent<Life>();
        _timeToinative = GetComponent<TimeToInative>(); 
        _collider = GetComponent<Collider>();
       
    }
    
    void Start()
    {
        _engineVehicle.volume = 0.2f;
        _smokeParticle.SetActive(false);
        _notLandingTrigger.SetActive(true);
        state = VehicleState.Follow;
         _particle.SetActive(false);
         deathAction = false;
        
    }

    void OnEnable()
    {
        _gunController[0].GetComponent<HelicopterShootPattern>().stopShoot = false;
        _gunController[0].GetComponent<HelicopterShootPattern>().shoot = true;
    }

    void Update()
    {
        EngineSound();
        
        switch(state)
        {
            case VehicleState.Follow:
            if(!_life.isDead)
            {

                if(!_playerMove._isDeath)
                {
                    _gunController[0].GetComponent<HelicopterShootPattern>().stopShoot = false;
                    _gunController[0].GetComponent<HelicopterShootPattern>().shoot = true;
                    //_gunController[1].GetComponent<HelicopterShootPattern>().stopShoot = false;
                    //_gunController[1].GetComponent<HelicopterShootPattern>().shoot = true;
                    _followTarget.FollowTarget(_playerMove.transform);
                    SetAnimationByAngle(_getAngle.angle);
                }
                else if(_playerMove._isDeath)
                {
                    state = VehicleState.Idle;
                }

                if(_cameraFrustrumTrigger.isInCameraFrustrum)
                {
                    _collider.enabled = true;
                }
                else if(!_cameraFrustrumTrigger.isInCameraFrustrum)
                {
                    _collider.enabled = false;
                }
            }
            else
            {
                state = VehicleState.Death;
            }
            break;
            
            case VehicleState.Idle:
            if(!_life.isDead)
            {
                if(_playerMove._isDeath)
                {
                    _followTarget.StopFollowIdle();
                    _gunController[0].GetComponent<HelicopterShootPattern>().stopShoot = true;
                    _gunController[0].GetComponent<HelicopterShootPattern>().shoot = false;
                  //  _gunController[1].GetComponent<HelicopterShootPattern>().stopShoot = true;
                   // _gunController[1].GetComponent<HelicopterShootPattern>().shoot = false;
                }
                else if(!_playerMove._isDeath)
                {
                    state = VehicleState.Follow;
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

    public void SetAnimationByAngle(float angle)
    {
            
            if(angle <= 90 && angle > -90f)
            {
                
                transform.eulerAngles = new Vector3(0,0,0);
            }
            else if(angle > 90f || angle < -90f)
            {
               
                transform.eulerAngles = new Vector3(0,-180,0);
            }

    }

    void Death()
    {
         if(!_disableNotLanding)
         {
             _notLandingTrigger.SetActive(false);
             _disableNotLanding = true;
         }
        
         
         if(!deathAction)
         {
              
             _engineVehicle.pitch = 0.7f;
             _smokeParticle.SetActive(true);
             _objectRotate.enabled = true;
             _gunController[0].GetComponent<HelicopterShootPattern>().stopShoot = true;
             _gunController[0].GetComponent<HelicopterShootPattern>().shoot = false;
             // _gunController[1].GetComponent<HelicopterShootPattern>().stopShoot = true;
            // _gunController[1].GetComponent<HelicopterShootPattern>().shoot = false;
             deathAction = true;
         }

       
         if(!_deathFinalImpact)
         {
             transform.position += new Vector3(0,-1*_speedGravity, 0) * Time.deltaTime;
         }

        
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

    public void OnTriggerStay(Collider col)
    {
       if(!_deathFinalImpact)
       {
            if(_disableNotLanding)
            {

                if(col.tag.Equals("Landing") || col.tag.Equals("Enemy") || col.tag.Equals("NotLanding") || col.tag.Equals("Player"))
                {   
               
                    if(_life.isDead)
                    {
                        _particle.SetActive(true);
                         _meshVehicle.SetActive(false);
                        _collider.enabled = false;
                        _deathFinalImpact = true;
                         _objectRotate.enabled = false;
                       
                    }   
      
                
                }
                else if(col.tag.Equals("Dangers"))
                {
         
                    if(_life.isDead)
                    {
                        _particle.SetActive(true);
                        _meshVehicle.SetActive(false);
                        _collider.enabled = false;
                        _deathFinalImpact = true;
                        _objectRotate.enabled = false;
                    }
      

                    if(col.GetComponent<DangersTrigger>() != null)
                    {       
                        col.GetComponent<DangersTrigger>().enabled = true; 
                    }

                }


            }

           
        }
    }

    public enum VehicleState
    {
        Idle = 0,
        Follow = 1, 
        Death = 2, 
    }
}
