using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VehicleShootPatern : MonoBehaviour
{
    [SerializeField]
    [Header("Pegar a referência de ângulo do objeto pai Veículo")]
    GetAngle _getAngle;

    [SerializeField]
    [Header("Passar a máquina controladora de estado desse veículo")]
    GameObject vehicleAIObject; 

    public float convertAngle; 

    public bool shoot, stopShoot;

    BulletsList _bulletsList; 
    
    int _currentShoot;

    AudioSource _audioSource;

    [SerializeField]
    [Header("Som do tiro")]
    AudioClip _audioClip;
    
    [Header("Informar o tipo de veículo")]
    public VehicleType _vehicleType;

    [SerializeField]
    [Header("Intervalo entre sequências de tiro")]
    float _timeBetweenSequence;

    [SerializeField]
    [Header("Intervalo entre os tiros da sequência")]
    float _timeBetweenShoots;

    [SerializeField]
    [Header("Quantos tiros tem a sequência?")]
    int _shootSequenceSize;



    void Awake()
    {
        _bulletsList = gameObject.transform.GetChild(1).GetComponent<BulletsList>();
        _audioSource = transform.parent.GetComponent<AudioSource>();
        
    }

    void Start()
    {
        shoot = true;
        stopShoot = true;
        StartCoroutine(ShootInterval(_timeBetweenSequence,_timeBetweenShoots,_shootSequenceSize));
    }

    public void ShootOnAngle()
    {
         
            float _temAngle = 0;
            convertAngle = _getAngle.angle;

            //Lado Esquerda ----------------------------------
            
            if(convertAngle >= -180f && convertAngle < -90f)
            {
                //0
                _temAngle = -180;
            }
            else if(convertAngle >= -90f && convertAngle <= 0f)
            {
                //0
                _temAngle = 0;
            }
            
              else if(convertAngle <= 180f && convertAngle > 150f)
            {
                //0
                _temAngle = -180;
            }
            
            else if(convertAngle <= 150f && convertAngle > 135f)
            {
                //30º
                _temAngle = -150;
            }
            else if(convertAngle <= 135f && convertAngle > 120f)
            {
                //45º
                _temAngle = -135;
            }
            else if(convertAngle <= 120f && convertAngle > 95f){
                 //60º
                _temAngle = -120;     
            }

            //Reto ----------------------------------- Achar um limite para ângulo reto

            else if(convertAngle <= 95f && convertAngle > 85f)
            {
                //90º
                _temAngle = -90;
                
            }
            
            //Lado Direito -----------------------------------
            
            else if(convertAngle <= 85f && convertAngle > 60f)
            {
                //60º
                if(_vehicleType != VehicleType.Fortress)
                {
                     _temAngle = -60;
                }
                else
                {
                     //Decidir se é válido manter o ângulo em 90 graus
                     _temAngle = -90;
                }
               
                
            } else if (convertAngle <= 60f && convertAngle > 45f)
            {
                //45º
                if(_vehicleType != VehicleType.Fortress)
                {
                    _temAngle = -45;
                }
                else
                {
                     _temAngle = -90;
                }
                
            } else if (convertAngle <= 45f && convertAngle > 30f)
            {
                //30º
                if(_vehicleType != VehicleType.Fortress)
                {
                    _temAngle = -30;
                }
                else
                {
                     _temAngle = -90;
                }
                
            }
            else if (convertAngle <= 30f && convertAngle > 0f)
            {
               //0
               if(_vehicleType != VehicleType.Fortress)
               {
                    _temAngle = 0; 
               }
               else
                {
                     _temAngle = -90;
                }
               
            }
          
            
            transform.localEulerAngles = new Vector3(_temAngle, 0,0);
    }

    public void ShootPooling()
    {
                  
            _bulletsList.bullets[_currentShoot].SetActive(true);
           if(_currentShoot <  _bulletsList.bullets.Count-1)
           {
             _currentShoot++;
           }
           else
           {
             _currentShoot= 0;
           }
    }
    
    public IEnumerator ShootInterval(float time, float timeBetweenShoots, int shootSequence)
    {
        while(shoot)
        {
              
            for(int i = 0; i < shootSequence; i++)
            {
                if(!stopShoot)
                {
                    ShootOnAngle();
                    
                    switch(_vehicleType)
                    {
                        case VehicleType.Tank:
                        var tankAI = vehicleAIObject.GetComponent<EnemyTankAI>();
                        tankAI.SetAnimationByAngle(convertAngle);
                        break;
                        case VehicleType.APC:
                        var apcAI = vehicleAIObject.GetComponent<EnemyApcAI>();
                        apcAI.SetAnimationByAngle(convertAngle);
                        break;
                        case VehicleType.AntiAircraft:
                        var aaAI = vehicleAIObject.GetComponent<EnemyAntiAircraftAI>();
                        aaAI.SetAnimationByAngle(convertAngle);
                        break;
                        case VehicleType.Truck:
                        Debug.Log("INTELIGÊNCIA ARTIFICAL DO CAMINHÕ");
                        break;
                         case VehicleType.Cannon:
                        var cannonAI = vehicleAIObject.GetComponent<EnemyCannonAI>();
                        cannonAI.SetAnimationByAngle(convertAngle);
                        break;
                        case VehicleType.Fortress:
                        Debug.Log("INTELIGÊNCIA ARTIFICAL DO Forte");
                        var fortressAI = vehicleAIObject.GetComponent<EnemyFortressBossAI>();
                        break;
                        case VehicleType.Submarine:
                        Debug.Log("INTELIGÊNCIA ARTIFICAL DO Submarino");
                        var submarineAI = vehicleAIObject.GetComponent<EnemyBossSubmarineAI>();
                        break;
                    }
                    _audioSource.PlayOneShot(_audioClip, 1f);
                    ShootPooling();
                    yield return new WaitForSeconds(timeBetweenShoots);
                }
            }
      
            yield return new WaitForSeconds(time); 
        }
        
    }

    public enum VehicleType
    {
        Tank = 0,
        APC = 1,
        Truck = 2,
        AntiAircraft = 3,
        Cannon = 4,
        Fortress = 5,
        Submarine = 6
    }
}
