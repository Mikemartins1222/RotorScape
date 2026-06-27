using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAntiAircraftAI : MonoBehaviour
{
public VehicleState state;

    Life _life;

    Waypoints _waypoints;

    TimeToInative _timeToinative;

    [SerializeField]
    [Header("Partícula de Explosão desse veículo")]
    GameObject _particle;

    bool deathAction;
    
    GameObject _meshVehicle;

    Collider _collider;

    GetAngle _getAngle;

    [SerializeField]
    [Header("Tempo para trocar de estado")]
    float _time;

    [SerializeField]
    [Header("Setar a rotação dos objetos")]
    ObjectRotate[] _wheels;

    [SerializeField]
    [Header("Passar aqui a torre do canhão")]
    GameObject _turret;
    
    [SerializeField]
    [Header("Passar aqui a barra de mira do canhão")]
    GameObject _gunMantlet;
    
    [SerializeField]
    [Header("Passar aqui o instancador de tiros")]
    GameObject _gunController;

    [SerializeField]
    [Header("Passar aqui o alinhamento dos tiros dos canhões")]
    Vector3[] _gunLocalPosition;

    [Header("Setar o trigger de detecção de câmera")]
    [SerializeField]
    CameraFrustrumTrigger _cameraFrustrumTrigger;

    [Header("Setar o controlador de som do motor")]
    [SerializeField]
    AudioSource _engineVehicle;

    [SerializeField]
    [Header("Luz da explosão")]
    GameObject _lightExplosion;


    void Awake()
    {
        _meshVehicle = this.gameObject.transform.GetChild(0).gameObject;
        _life = GetComponent<Life>();
        _waypoints = GetComponent<Waypoints>();
        _timeToinative = GetComponent<TimeToInative>(); 
        _collider = GetComponent<Collider>();
        _getAngle = GetComponent<GetAngle>();
    }
    
    void Start()
    {
        _gunController.GetComponent<VehicleShootPatern>().stopShoot = true;
        state = VehicleState.Walk;
         StartCoroutine(ChangeNewState(_time));
         _particle.SetActive(false);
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

    public void SetAnimationByAngle(float angle)
    {
        
            if(angle >= -180f && angle < -90f)
            {
                //0
                _turret.transform.localEulerAngles = new Vector3(0,-180,0);
                _gunMantlet.transform.localEulerAngles = new Vector3(0,0,0);
               // _gunController.transform.localPosition = new Vector3(_gunController.transform.localPosition.x,0.717f,
               // 0.02f);
                _gunController.transform.localPosition = new Vector3(_gunLocalPosition[3].x, _gunLocalPosition[3].y, _gunLocalPosition[3].z);
              
            }
            else if(angle >= -90f && angle <= 0f)
            {
                //0
                _turret.transform.localEulerAngles = new Vector3(0,0,0); 
                _gunMantlet.transform.localEulerAngles = new Vector3(0,0,0);
                //_gunController.transform.localPosition = new Vector3(_gunController.transform.localPosition.x,0.717f,
                //0.02f);
                 _gunController.transform.localPosition = new Vector3(_gunLocalPosition[3].x, _gunLocalPosition[3].y, _gunLocalPosition[3].z);
              

            }
            
              else if(angle <= 180f && angle > 150f)
            {
                //0
               _turret.transform.localEulerAngles = new Vector3(0,-180,0);
               _gunMantlet.transform.localEulerAngles = new Vector3(0,0,0);  
                //_gunController.transform.localPosition = new Vector3(_gunController.transform.localPosition.x,0.717f,
                //0.02f);
                _gunController.transform.localPosition = new Vector3(_gunLocalPosition[3].x, _gunLocalPosition[3].y, _gunLocalPosition[3].z);
            }
            
            else if(angle <= 150f && angle > 135f)
            {
                //30º
               _turret.transform.localEulerAngles = new Vector3(0,-180,0);
                _gunMantlet.transform.localEulerAngles = new Vector3(0,0,-30);
                // _gunController.transform.localPosition = new Vector3(_gunController.transform.localPosition.x,_gunController.transform.localPosition.y,
                //-1.401f);
                _gunController.transform.localPosition = new Vector3(_gunLocalPosition[7].x, _gunLocalPosition[7].y, _gunLocalPosition[7].z);
            }
            else if(angle <= 135f && angle > 120f)
            {
                //45º
                _turret.transform.localEulerAngles = new Vector3(0,-180,0);  
                _gunMantlet.transform.localEulerAngles = new Vector3(0,0,-45);
               // _gunController.transform.localPosition = new Vector3(_gunController.transform.localPosition.x,_gunController.transform.localPosition.y,
               // -1.401f);
               _gunController.transform.localPosition = new Vector3(_gunLocalPosition[6].x, _gunLocalPosition[6].y, _gunLocalPosition[6].z);
            }
            else if(angle <= 120f && angle > 95f){
                //60º
                _turret.transform.localEulerAngles = new Vector3(0,-180,0);  
                _gunMantlet.transform.localEulerAngles = new Vector3(0,0,-60);
                //_gunController.transform.localPosition = new Vector3(_gunController.transform.localPosition.x,_gunController.transform.localPosition.y,
                //-1.401f);
                _gunController.transform.localPosition = new Vector3(_gunLocalPosition[5].x, _gunLocalPosition[5].y, _gunLocalPosition[5].z);
            }
            //Reto ----------------------------------- Achar um limite para ângulo reto
              else if(angle <= 95f && angle > 85f)
            {
                //90º
                _turret.transform.localEulerAngles = new Vector3(0,-90,0);
                _gunMantlet.transform.localEulerAngles = new Vector3(0,0,-60);
               //  _gunController.transform.localPosition = new Vector3(_gunController.transform.localPosition.x,_gunController.transform.localPosition.y,
               // 0.02f);  
               _gunController.transform.localPosition = new Vector3(_gunLocalPosition[0].x, _gunLocalPosition[0].y, _gunLocalPosition[0].z);
            }
            else if(angle <= 85f && angle > 60f)
            {
                //60º
                _turret.transform.localEulerAngles = new Vector3(0,0,0);  
                _gunMantlet.transform.localEulerAngles = new Vector3(0,0,-60);
                //_gunController.transform.localPosition = new Vector3(_gunController.transform.localPosition.x,_gunController.transform.localPosition.y,
               // 1.401f);
               _gunController.transform.localPosition = new Vector3(_gunLocalPosition[4].x, _gunLocalPosition[4].y, _gunLocalPosition[4].z);

            } else if (angle <= 60f && angle > 45f)
            {
                //45º
                 _turret.transform.localEulerAngles = new Vector3(0,0,0); 
                 _gunMantlet.transform.localEulerAngles = new Vector3(0,0,-45);
                //_gunController.transform.localPosition = new Vector3(_gunController.transform.localPosition.x,_gunController.transform.localPosition.y,
               // 1.401f);
               _gunController.transform.localPosition = new Vector3(_gunLocalPosition[1].x, _gunLocalPosition[1].y, _gunLocalPosition[1].z);

            } else if (angle <= 45f && angle > 30f)
            {
               //30º
                _turret.transform.localEulerAngles = new Vector3(0,0,0); 
                _gunMantlet.transform.localEulerAngles = new Vector3(0,0,-30);
                //_gunController.transform.localPosition = new Vector3(_gunController.transform.localPosition.x, 1.368f,
                //1.667f);
                _gunController.transform.localPosition = new Vector3(_gunLocalPosition[2].x, _gunLocalPosition[2].y, _gunLocalPosition[2].z);
            }
             else if (angle <= 30f && angle > 0f)
            {
                 //0
                _turret.transform.localEulerAngles = new Vector3(0,0,0); 
                _gunMantlet.transform.localEulerAngles = new Vector3(0,0,0);
                //_gunController.transform.localPosition = new Vector3(_gunController.transform.localPosition.x,0.717f,
               // 1.401f);
                _gunController.transform.localPosition = new Vector3(_gunLocalPosition[3].x, _gunLocalPosition[3].y, _gunLocalPosition[3].z);
                //Não chumbar o vetor de posição z, pois cada veículo terá uma posição z diferente
            }
    }

     void Death()
    {
         if(!deathAction)
         {
            StartCoroutine(ExplosionLight());
             _gunController.GetComponent<VehicleShootPatern>().stopShoot = true;
             _gunController.GetComponent<VehicleShootPatern>().shoot = false;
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
                         _collider.enabled = true;
                         _gunController.GetComponent<VehicleShootPatern>().stopShoot = false;
                        state = VehicleState.Attack;
                    }
            }
            else if(!_cameraFrustrumTrigger.isInCameraFrustrum)
            {
                 if(!_life.isDead)
                    {
                         _collider.enabled = false;
                         _gunController.GetComponent<VehicleShootPatern>().stopShoot = true;
                         state = VehicleState.Walk;
                    }
            }
            
            yield return new WaitForSeconds(0.5f);
            state = VehicleState.Walk;
        }
    }
}
