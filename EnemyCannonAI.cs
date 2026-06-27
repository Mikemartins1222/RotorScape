using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCannonAI : MonoBehaviour
{
   public VehicleState state;

    Life _life;

    EnemyShootPattern _enemyShootPattern;

    TimeToInative _timeToinative;

    [SerializeField]
    [Header("Partícula de Explosão desse veículo")]
    GameObject _particle;

    bool deathAction;
    
    GameObject _meshVehicle;

    Collider _collider;

    GetAngle _getAngle;

    [SerializeField]
    [Header("Passar aqui a torre do canhão")]
    GameObject _turret;
    
    [SerializeField]
    [Header("Passar aqui a barra de mira do canhão")]
    GameObject _gunMantlet;

    [Header("Rotação Angular para o canhão")]
    [SerializeField]
    Vector3[] _cannonAngleRotation;
    
    [SerializeField]
    [Header("Passar aqui o instancador de tiros")]
    GameObject _gunController;

    [SerializeField]
    [Header("Passar aqui o alinhamento dos tiros dos canhões")]
    Vector3[] _gunLocalPosition;

    [Header("Setar o trigger de detecção de câmera")]
    [SerializeField]
    CameraFrustrumTrigger _cameraFrustrumTrigger;

    [SerializeField]
    [Header("Luz da explosão")]
    GameObject _lightExplosion;

   
      void Awake()
    {
        _meshVehicle = this.gameObject.transform.GetChild(0).gameObject;
        _life = GetComponent<Life>();
        _timeToinative = GetComponent<TimeToInative>(); 
        _collider = GetComponent<Collider>();
        _getAngle = GetComponent<GetAngle>();
    }

    void Start()
    {
        state = VehicleState.Attack;
         _particle.SetActive(false);
         deathAction = false;
          _lightExplosion.SetActive(false);
        //_enemyShootPattern.shoot = true;
        //_enemyShootPattern.stopShoot = false;
        
    }

        void Update()
    {
        switch(state)
        {
            case VehicleState.Idle:
            if(!_life.isDead)
            {
                 _collider.enabled = false;
                 _gunController.GetComponent<VehicleShootPatern>().stopShoot = true;

                if(_cameraFrustrumTrigger.isInCameraFrustrum)
                {
                    
                    if(!_life.isDead)
                    {
                        state = VehicleState.Attack;
                    }
                }
            }
            else
            {
                state = VehicleState.Death;
            }
            break;
            
            
            case VehicleState.Attack:
            
            if(!_life.isDead)
            {
                 _collider.enabled = true;
                _gunController.GetComponent<VehicleShootPatern>().stopShoot = false;
                if(!_cameraFrustrumTrigger.isInCameraFrustrum)
                {
                   
                    if(!_life.isDead)
                    {
                        state = VehicleState.Idle;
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
                _turret.transform.localEulerAngles = new Vector3(0,0,-180);
                //_gunMantlet.transform.localEulerAngles = new Vector3(0,0,0);
                _gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[0].x,_cannonAngleRotation[0].y,_cannonAngleRotation[0].z); 
               _gunController.transform.localPosition = new Vector3(_gunLocalPosition[3].x, _gunLocalPosition[3].y, _gunLocalPosition[3].z);
               //Ajustar ângulo de todos os GunControllers

              
            }
            else if(angle >= -90f && angle <= 0f)
            {
                //0
                _turret.transform.localEulerAngles = new Vector3(0,0,0); 
                //_gunMantlet.transform.localEulerAngles = new Vector3(0,0,0);
                _gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[0].x,_cannonAngleRotation[0].y,_cannonAngleRotation[0].z); 
                _gunController.transform.localPosition = new Vector3(_gunLocalPosition[3].x, _gunLocalPosition[3].y, _gunLocalPosition[3].z);
              

            }
            
              else if(angle <= 180f && angle > 150f)
            {
                //0
               _turret.transform.localEulerAngles = new Vector3(0,0,-180);
               //_gunMantlet.transform.localEulerAngles = new Vector3(0,0,0); 
               _gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[0].x,_cannonAngleRotation[0].y,_cannonAngleRotation[0].z); 
                _gunController.transform.localPosition = new Vector3(_gunLocalPosition[3].x, _gunLocalPosition[3].y, _gunLocalPosition[3].z);
            }
            
            else if(angle <= 150f && angle > 135f)
            {
                //30º
                _turret.transform.localEulerAngles = new Vector3(0,0,-180);  
                //_gunMantlet.transform.localEulerAngles = new Vector3(0,30,0);
                _gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[1].x,_cannonAngleRotation[1].y,_cannonAngleRotation[1].z);
                _gunController.transform.localPosition = new Vector3(_gunLocalPosition[7].x, _gunLocalPosition[7].y, _gunLocalPosition[7].z);
                //1.134, -0.461
            }
            else if(angle <= 135f && angle > 120f)
            {
                //45º
                _turret.transform.localEulerAngles = new Vector3(0,0,-180);  
                //_gunMantlet.transform.localEulerAngles = new Vector3(0,45,0);
                _gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[2].x,_cannonAngleRotation[2].y,_cannonAngleRotation[2].z);
                _gunController.transform.localPosition = new Vector3(_gunLocalPosition[6].x, _gunLocalPosition[6].y, _gunLocalPosition[6].z);
                //0.936, -0.254
            }
            else if(angle <= 120f && angle > 95f){
                //60º
                _turret.transform.localEulerAngles = new Vector3(0,0,-180);  
                //_gunMantlet.transform.localEulerAngles = new Vector3(0,60,0);
                _gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[3].x,_cannonAngleRotation[3].y,_cannonAngleRotation[3].z);
                _gunController.transform.localPosition = new Vector3(_gunLocalPosition[5].x, _gunLocalPosition[5].y, _gunLocalPosition[5].z);
                //0.18, 0.06
            }
            //Reto ----------------------------------- Achar um limite para ângulo reto
              else if(angle <= 95f && angle > 85f)
            {
                //90º
                _turret.transform.localEulerAngles = new Vector3(0,0,-90);
                //_gunMantlet.transform.localEulerAngles = new Vector3(0,60,0);
                _gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[3].x,_cannonAngleRotation[3].y,_cannonAngleRotation[3].z);
                _gunController.transform.localPosition = new Vector3(_gunLocalPosition[0].x, _gunLocalPosition[0].y, _gunLocalPosition[0].z);
            }
            else if(angle <= 85f && angle > 60f)
            {
                //60º
                _turret.transform.localEulerAngles = new Vector3(0,0,0); 
               // _gunMantlet.transform.localEulerAngles = new Vector3(0,60,0);
               _gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[3].x,_cannonAngleRotation[3].y,_cannonAngleRotation[3].z);
                _gunController.transform.localPosition = new Vector3(_gunLocalPosition[4].x, _gunLocalPosition[4].y, _gunLocalPosition[4].z);
                //0.2, -0.59
            } else if (angle <= 60f && angle > 45f)
            {
                //45º
                 _turret.transform.localEulerAngles = new Vector3(0,0,0); 
                 //_gunMantlet.transform.localEulerAngles = new Vector3(0,45,0);
                 _gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[2].x,_cannonAngleRotation[2].y,_cannonAngleRotation[2].z);
                _gunController.transform.localPosition = new Vector3(_gunLocalPosition[1].x, _gunLocalPosition[1].y, _gunLocalPosition[1].z);
                //0.47, -0.72
           
            } else if (angle <= 45f && angle > 30f)
            {
               //30º
                _turret.transform.localEulerAngles = new Vector3(0,0,0); 
                //_gunMantlet.transform.localEulerAngles = new Vector3(0,30,0);
                _gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[1].x,_cannonAngleRotation[1].y,_cannonAngleRotation[1].z);
                _gunController.transform.localPosition = new Vector3(_gunLocalPosition[2].x, _gunLocalPosition[2].y, _gunLocalPosition[2].z);
                //0.751, -0.682
            }
             else if (angle <= 30f && angle > 0f)
            {
                 //0
                _turret.transform.localEulerAngles = new Vector3(0,0,0); 
                //_gunMantlet.transform.localEulerAngles = new Vector3(0,0,0);
                _gunMantlet.transform.localEulerAngles = new Vector3(_cannonAngleRotation[0].x,_cannonAngleRotation[0].y,_cannonAngleRotation[0].z);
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


    public enum VehicleState
    {
        Attack = 0,
        Death = 1, 
        
        Idle = 2,
    }
}
