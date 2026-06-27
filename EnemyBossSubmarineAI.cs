using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBossSubmarineAI : MonoBehaviour
{
public BossAgressiveState state;
public BossMoviment bossMoviment;

    Life _life;

    EnemyShootPattern _enemyShootPattern;

    TimeToInative _timeToinative;

    [SerializeField]
    [Header("Partícula de Explosão desse veículo")]
    GameObject[] _particle;

    bool deathAction;
    
    GameObject _meshVehicle;

    Collider _collider;

    GetAngle _getAngle;
    
    [SerializeField]
    [Header("Passar aqui o instancador de tiros")]
    GameObject[] _gunController;
    //Passar mais instancioadores de tiro

    [Header("Setar o trigger de detecção de câmera")]
    [SerializeField]
    CameraFrustrumTrigger _cameraFrustrumTrigger;

    [SerializeField]
    [Header("Luz da explosão")]
    GameObject _lightExplosion;

    Waypoints _waypoints;

    [Header("Tempo Máximo Submerso")]
    [SerializeField]
    float  _maxTimeToTransitionSubmerse;
    
    [Header("Tempo Máximo na Superfície")]
    [SerializeField]
    float  _maxTimeToTransitionSurface;
    
    float _timeToTransition;

    [Header("Partícula de fumaça")]
    [SerializeField]
    GameObject[] _smokeParticle;

    [Header("Partícula de água")]
    [SerializeField]
   ParticleSystem[] _waterParticle;

    bool _isSpawnSmokeParticle;

    [Header("Transição para troca de agressividade")]
    [SerializeField]
    float[] _agressiveLife;

    bool _isChangeState;

    
   
   
      void Awake()
    {
        
        _meshVehicle = this.gameObject.transform.GetChild(0).gameObject;
        _life = GetComponent<Life>();
        _timeToinative = GetComponent<TimeToInative>(); 
        _collider = GetComponent<Collider>();
        _getAngle = GetComponent<GetAngle>();
        _waypoints = GetComponent<Waypoints>();
    }

    void Start()
    {
        
        _isChangeState = false;
        _smokeParticle[0].SetActive(false);
        _smokeParticle[1].SetActive(false);
        _smokeParticle[2].SetActive(false);

  

        for(int i = 0; i < _particle.Length; i++)
        {
            _particle[i].SetActive(false);
        }

         deathAction = false;
          _lightExplosion.SetActive(false);
          bossMoviment = BossMoviment.IdleSurface;
         
        
    }


    void Update()
    {
        switch(bossMoviment)
        {
            case BossMoviment.TransitionToSurface:
            

             if(!_waterParticle[0].isPlaying)
             {
                _waterParticle[0].Play();

             }
            

                
            if(state != BossAgressiveState.Death)
            {
                state = BossAgressiveState.DontShoot;
            }
             
             AgressiveSwitcher();
            
            _waypoints.WalkingBetweenWaypointsWithNoRotation();

                if(_waypoints.changeState)
                {
                    bossMoviment = BossMoviment.IdleSurface;
                    _waypoints.changeState = false;
                }
      
         
            break;
            
            case BossMoviment.TransitionToSubmerse:
            
           
            if(!_waterParticle[0].isPlaying)
            {
                 _waterParticle[0].Play();

            }
           

            
            if(state != BossAgressiveState.Death)
            {
                state = BossAgressiveState.DontShoot;
                
            }

            AgressiveSwitcher();
           
            _waypoints.WalkingBetweenWaypointsWithNoRotation();
 
                if(_waypoints.changeState)
                {
                    bossMoviment = BossMoviment.IdleSubmerse;
                    _waypoints.changeState = false;
                }

            break;

            case BossMoviment.IdleSurface:
            

            _waterParticle[0].Stop();
                

            
            state = BossAgressiveState.DontShoot;
            TimeToChangeMoveState(_maxTimeToTransitionSubmerse);
            AgressiveSwitcher();
            Debug.Log("NÃO DISPARAR ARMAS");
            
            break;

            case BossMoviment.IdleSubmerse:
           
            
            _waterParticle[0].Stop();
                
            
            TimeToChangeMoveState(_maxTimeToTransitionSurface);
            AgressiveSwitcher();
            Debug.Log("DISPARAR ARMAS");
            break;

        }
    }

    public void AgressiveSwitcher()
    {
        switch(state)
        {
            case BossAgressiveState.DontShoot:
            if(!_life.isDead)
            {
                 
      
                 for(int i = 0; i < _gunController.Length; i++)
                 {
                     _gunController[i].GetComponent<VehicleShootPatern>().stopShoot = true;
                 }

                 
                 if(_life.life > _agressiveLife[1])
                 {
                     if(bossMoviment == BossMoviment.IdleSubmerse)
                     {
                            state = BossAgressiveState.AgressiveBehaviourLight;
                     }
                 }
                 
                 else if(_life.life <= _agressiveLife[1] && _life.life > _agressiveLife[2])
                 {
                            _isSpawnSmokeParticle = false;
                             _smokeParticle[0].SetActive(true);
                            
                            if(bossMoviment == BossMoviment.IdleSubmerse)
                            {
                                state = BossAgressiveState.AgressiveBehaviourMedium;
                            }
                            
                 }
                 else if(_life.life <= _agressiveLife[2] && _life.life > 0)
                 {
                            _isSpawnSmokeParticle = false;
                            _smokeParticle[1].SetActive(true);
                            
                            if(bossMoviment == BossMoviment.IdleSubmerse)
                            {
                                state = BossAgressiveState.AgressiveBehaviourHigh;
                            }
                 }
                

                if(_cameraFrustrumTrigger.isInCameraFrustrum)
                {
                    

                    _collider.enabled = true;
        
                }
                else
                {
                    _collider.enabled = false;
                }
            }
            else
            {
                state = BossAgressiveState.Death;
            }
            break;
            
            
            case BossAgressiveState.AgressiveBehaviourLight:
            
            if(!_life.isDead)
            {
                        //adicionar a explosão em série igual no trem
                        for(int i = 0; i < _gunController.Length-3; i++)
                        {
                            _gunController[i].GetComponent<VehicleShootPatern>().stopShoot = false;
                            _gunController[i].GetComponent<VehicleShootPatern>().shoot = true;
                        } 
                      
                
                
                       if(_life.life <= _agressiveLife[1] && _life.life > _agressiveLife[2])
                       {
                            _isSpawnSmokeParticle = false;
                            state = BossAgressiveState.AgressiveBehaviourMedium;
                       }
                       else if(_life.life <= _agressiveLife[2] && _life.life > 0)
                       {
                            _isSpawnSmokeParticle = false;
                            state = BossAgressiveState.AgressiveBehaviourHigh;
                       }

                
                if(_cameraFrustrumTrigger.isInCameraFrustrum)
                {
                    

                    _collider.enabled = true;
        
                }
                else
                {
                    _collider.enabled = false;
                }
            }
            else
            {
                state = BossAgressiveState.Death;
            }
            break;


            case BossAgressiveState.AgressiveBehaviourMedium:
            
            if(!_life.isDead)
            {
               
                        
                        
                 for(int i = 0; i < _gunController.Length-1; i++)
                 {
                        _gunController[i].GetComponent<VehicleShootPatern>().stopShoot = false;
                        _gunController[i].GetComponent<VehicleShootPatern>().shoot = true;
                 } 
                       
                 
                 if(!_isSpawnSmokeParticle)
                 {   
                             _smokeParticle[0].SetActive(true);
                             _isSpawnSmokeParticle = true;
                 }
                
                
                _gunController[0].GetComponent<VehicleShootPatern>().stopShoot = false;

                if(_life.life <= _agressiveLife[2] && _life.life > 0)
                {
                            _isSpawnSmokeParticle = false;
                            state = BossAgressiveState.AgressiveBehaviourHigh;  
                }
                

                if(_cameraFrustrumTrigger.isInCameraFrustrum)
                {
                    

                    _collider.enabled = true;
        
                }
                else
                {
                    _collider.enabled = false;
                }
            }
            else
            {
                state = BossAgressiveState.Death;
            }
            break;


            case BossAgressiveState.AgressiveBehaviourHigh:
            
            if(!_life.isDead)
            {
                 //Subsituir por //For
                 //Corrigir erro de null excpetion do míssel guiado 
                     
                for(int i = 0; i < _gunController.Length; i++)
                {
                        _gunController[i].GetComponent<VehicleShootPatern>().stopShoot = false;
                        _gunController[i].GetComponent<VehicleShootPatern>().shoot = true;
                 } 
                     

                 
                 
                 if(!_isSpawnSmokeParticle)
                 {   
                        _smokeParticle[1].SetActive(true);
                        _isSpawnSmokeParticle = true;
                 }
                
                _gunController[0].GetComponent<VehicleShootPatern>().stopShoot = false;
                
                if(_cameraFrustrumTrigger.isInCameraFrustrum)
                {
                    

                    _collider.enabled = true;
        
                }
                else
                {
                    _collider.enabled = false;
                }
            }
            else
            {
                state = BossAgressiveState.Death;
            }
            break;


            case BossAgressiveState.Death:
    
            Death();
            StartCoroutine(_timeToinative.InativeGameObject(5f, gameObject));
            break;
        }
    }

    public void SetAnimationByAngle(float angle)
    {
        
            if(angle >= -180f && angle < -90f)
            {
                //0
                //_turret.transform.localEulerAngles = new Vector3(0,0,-180);
                //_gunMantlet.transform.localEulerAngles = new Vector3(0,0,0);
                //_gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[0].x,_cannonAngleRotation[0].y,_cannonAngleRotation[0].z); 
              // _gunController.transform.localPosition = new Vector3(_gunLocalPosition[3].x, _gunLocalPosition[3].y, _gunLocalPosition[3].z);
               //Ajustar ângulo de todos os GunControllers

              
            }
            else if(angle >= -90f && angle <= 0f)
            {
                //0
               // _turret.transform.localEulerAngles = new Vector3(0,0,0); 
                //_gunMantlet.transform.localEulerAngles = new Vector3(0,0,0);
                //_gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[0].x,_cannonAngleRotation[0].y,_cannonAngleRotation[0].z); 
               // _gunController.transform.localPosition = new Vector3(_gunLocalPosition[3].x, _gunLocalPosition[3].y, _gunLocalPosition[3].z);
              

            }
            
              else if(angle <= 180f && angle > 150f)
            {
                //0
              // _turret.transform.localEulerAngles = new Vector3(0,0,-180);
               //_gunMantlet.transform.localEulerAngles = new Vector3(0,0,0); 
              // _gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[0].x,_cannonAngleRotation[0].y,_cannonAngleRotation[0].z); 
              //  _gunController.transform.localPosition = new Vector3(_gunLocalPosition[3].x, _gunLocalPosition[3].y, _gunLocalPosition[3].z);
            }
            
            else if(angle <= 150f && angle > 135f)
            {
                //30º
               // _turret.transform.localEulerAngles = new Vector3(0,0,-180);  
                //_gunMantlet.transform.localEulerAngles = new Vector3(0,30,0);
               // _gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[1].x,_cannonAngleRotation[1].y,_cannonAngleRotation[1].z);
               // _gunController.transform.localPosition = new Vector3(_gunLocalPosition[7].x, _gunLocalPosition[7].y, _gunLocalPosition[7].z);
                //1.134, -0.461
            }
            else if(angle <= 135f && angle > 120f)
            {
                //45º
              //  _turret.transform.localEulerAngles = new Vector3(0,0,-180);  
                //_gunMantlet.transform.localEulerAngles = new Vector3(0,45,0);
               // _gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[2].x,_cannonAngleRotation[2].y,_cannonAngleRotation[2].z);
               // _gunController.transform.localPosition = new Vector3(_gunLocalPosition[6].x, _gunLocalPosition[6].y, _gunLocalPosition[6].z);
                //0.936, -0.254
            }
            else if(angle <= 120f && angle > 95f){
                //60º
               // _turret.transform.localEulerAngles = new Vector3(0,0,-180);  
                //_gunMantlet.transform.localEulerAngles = new Vector3(0,60,0);
               // _gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[3].x,_cannonAngleRotation[3].y,_cannonAngleRotation[3].z);
               // _gunController.transform.localPosition = new Vector3(_gunLocalPosition[5].x, _gunLocalPosition[5].y, _gunLocalPosition[5].z);
                //0.18, 0.06
            }
            //Reto ----------------------------------- Achar um limite para ângulo reto
              else if(angle <= 95f && angle > 85f)
            {
                //90º
               // _turret.transform.localEulerAngles = new Vector3(0,0,-90);
                //_gunMantlet.transform.localEulerAngles = new Vector3(0,60,0);
               // _gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[3].x,_cannonAngleRotation[3].y,_cannonAngleRotation[3].z);
               // _gunController.transform.localPosition = new Vector3(_gunLocalPosition[0].x, _gunLocalPosition[0].y, _gunLocalPosition[0].z);
            }
            else if(angle <= 85f && angle > 60f)
            {
                //60º
              //  _turret.transform.localEulerAngles = new Vector3(0,0,0); 
               // _gunMantlet.transform.localEulerAngles = new Vector3(0,60,0);
              // _gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[3].x,_cannonAngleRotation[3].y,_cannonAngleRotation[3].z);
               // _gunController.transform.localPosition = new Vector3(_gunLocalPosition[4].x, _gunLocalPosition[4].y, _gunLocalPosition[4].z);
                //0.2, -0.59
            } else if (angle <= 60f && angle > 45f)
            {
                //45º
               //  _turret.transform.localEulerAngles = new Vector3(0,0,0); 
                 //_gunMantlet.transform.localEulerAngles = new Vector3(0,45,0);
               //  _gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[2].x,_cannonAngleRotation[2].y,_cannonAngleRotation[2].z);
               // _gunController.transform.localPosition = new Vector3(_gunLocalPosition[1].x, _gunLocalPosition[1].y, _gunLocalPosition[1].z);
                //0.47, -0.72
           
            } else if (angle <= 45f && angle > 30f)
            {
               //30º
              //  _turret.transform.localEulerAngles = new Vector3(0,0,0); 
                //_gunMantlet.transform.localEulerAngles = new Vector3(0,30,0);
              //  _gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[1].x,_cannonAngleRotation[1].y,_cannonAngleRotation[1].z);
              //  _gunController.transform.localPosition = new Vector3(_gunLocalPosition[2].x, _gunLocalPosition[2].y, _gunLocalPosition[2].z);
                //0.751, -0.682
            }
             else if (angle <= 30f && angle > 0f)
            {
                 //0
               // _turret.transform.localEulerAngles = new Vector3(0,0,0); 
                //_gunMantlet.transform.localEulerAngles = new Vector3(0,0,0);
              //  _gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[0].x,_cannonAngleRotation[0].y,_cannonAngleRotation[0].z);
              //  _gunController.transform.localPosition = new Vector3(_gunLocalPosition[3].x, _gunLocalPosition[3].y, _gunLocalPosition[3].z);
                //Não chumbar o vetor de posição z, pois cada veículo terá uma posição z diferente
            }
    }

    void Death()
    {
         if(!deathAction)
         {
             
            for(int i=0; i < _waterParticle.Length; i++)
            {
                //_waterParticle[i].SetActive(false);
                
            }
             
             StartCoroutine(ExplosionSequence());
             StartCoroutine(ExplosionLight());
             
             for(int i = 0; i < _gunController.Length; i++)
             {
                 _gunController[i].GetComponent<VehicleShootPatern>().stopShoot = true;
                _gunController[i].GetComponent<VehicleShootPatern>().shoot = false;
             }
             
             GameDataManager.Instance.DecreaseTarget(this.gameObject.transform.parent.gameObject);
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

    public IEnumerator ExplosionSequence()
    {
         
          _particle[0].SetActive(true);
         yield return new WaitForSeconds(0.2f);
          _particle[1].SetActive(true);
         yield return new WaitForSeconds(0.2f);
          _particle[2].SetActive(true);
         yield return new WaitForSeconds(0.2f);
         _particle[3].SetActive(true);
         yield return new WaitForSeconds(0.2f);
         _meshVehicle.SetActive(false);
         

    }

    public void TimeToChangeMoveState(float time)
    {
        
         _timeToTransition += Time.deltaTime;
        
          if(_timeToTransition >= time)
          {
                 _timeToTransition = 0;
                if(bossMoviment == BossMoviment.IdleSubmerse)
                {
                    bossMoviment = BossMoviment.TransitionToSurface;
                }
                else if(bossMoviment == BossMoviment.IdleSurface)
                {
                    bossMoviment = BossMoviment.TransitionToSubmerse;
                }
                
          }  
  
    }


    public enum BossAgressiveState
    {
        AgressiveBehaviourLight = 0,
        Death = 1, 
        
        DontShoot = 2,

        AgressiveBehaviourMedium = 3, 

        AgressiveBehaviourHigh = 4, 

    }

    public enum BossMoviment
    {
        TransitionToSurface = 0,
        TransitionToSubmerse = 1,

        IdleSurface = 2,

        IdleSubmerse = 3,

        IdleDeath = 4
    }
}
