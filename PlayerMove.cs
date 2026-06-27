using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{

    [SerializeField]
     float _posZ, _posY, _posX,_pitch, _roll, _rotation = 0;

     public float posZRef;

    public float yAxis;

    [Header("Velocidade de deslocamento do helicóptero")]
    public float movSpeed, rotSpeed, forwardSpeed;

    bool turnLeft, turnRight;

    public YawHelicopter yawHelicopter;

    Rigidbody _rb; 

    CharacterController _characterController;

    Vector3 _movVector3, _rotTo;

    [Header("Amplitude da flutuação")]
    [SerializeField]
    float _sinAmplitude;

    [Header("Frequência da flutuação")]
    [SerializeField]
    float _sinFrequency;

    [Header("Ângulo Máximo e Mínimo de Inclinação")]
    [SerializeField]
    float _maxAngle, _minAngle;
    Quaternion _quaternion;

    [Header("Verifica se o helicóptero está morto ou vivo")]
    [SerializeField]
    public bool _isDeath, isDeathInDown, goingDownMessageSound;

    public GameObject _particleExplosion;
    public GameObject _activeHelicopterFeedbackExplosion;

    AudioSource _particleAudioSouce;

    ObjectRotate _objectRotate;
    
    float _fallForce;

    [Header("Força de deflecção quando o helicóptero bate em algo")]
    [SerializeField]
    float _impactDamageForce;
    
    float _impactTime;

    bool _canReceiveImpact, _dontTurn;

    public bool freezeMove;

    public bool _deathFinalImpact;

    public bool _dontPitchOrRoll;
    
    PlayerHelicopterRaycast _playerHelicopterRaycast;

    PlayerLife _playerLife;

    [SerializeField]
    [Header("Passar o material aplicado para feedback de dano")]
    Material _material;
    
    [SerializeField]
    [Header("Passar o renderer aplicado para feedback de dano")]
    Renderer _renderer;

    [Header("Som de choque com estrutura")]
    [SerializeField]
    AudioSource _chockeAudioSource;

    PlayerRadio _playerRadio;

    [Header("Velocidade lateral do helicóptero")]
    [SerializeField]
    float _sideHelicopterSpeed;

    void Awake()
    {
         _playerHelicopterRaycast = GameObject.Find("RayCast").GetComponent<PlayerHelicopterRaycast>();
         _playerLife = GetComponent<PlayerLife>();
        _rb = GetComponent<Rigidbody>();
        _objectRotate = GetComponent<ObjectRotate>();
        _particleAudioSouce = _particleExplosion.GetComponent<AudioSource>(); 
        _material = _renderer.material;
        _playerRadio = (PlayerRadio)FindObjectOfType(typeof(PlayerRadio));

        
    }
    void Start()
    {
        _material = _renderer.material;
        yawHelicopter = YawHelicopter.Front; 
        _objectRotate.enabled = false;
        _canReceiveImpact = true;
        _deathFinalImpact = false;
        _impactTime = 0;
    }

    void Update()
    {
        _dontTurn = _playerHelicopterRaycast.dontTurnHelicopter; 
        _dontPitchOrRoll = _playerHelicopterRaycast._isInFloor; 
        _isDeath = _playerLife.isDeath;
        _particleExplosion.transform.position = transform.position;
        posZRef = _posZ;
        
        
        if(!_isDeath)
        {
            if(!freezeMove)
            {
                FlyingMove();
            }
        }
        else
        {
            if(!isDeathInDown)
            {
                DeathMove();
            }
        }
    }


    void FlyingMove()
    {
        _posY = GameControllerManager.Instance.inputPosY;
        _posZ = GameControllerManager.Instance.inputPosZ;  
       
         yAxis = Mathf.Sin(Time.time * _sinFrequency); 
         yAxis = yAxis/_sinAmplitude;
        _rb.velocity = new Vector3(transform.position.x, _posY + yAxis, _posZ * forwardSpeed) * movSpeed * Time.deltaTime; 
 
        switch(yawHelicopter)
        {
            case YawHelicopter.Front:
            forwardSpeed = 2f;
            Pitch();
            break;
            case YawHelicopter.Right:
            
                if(_posZ > 0)
                {
                    forwardSpeed = _sideHelicopterSpeed;
                }
                else
                {
                    forwardSpeed = 2f;
                }
            
            BackwardRoll();
            break;
            case YawHelicopter.Left:
                
                if(_posZ < 0)
                {
                    forwardSpeed =  _sideHelicopterSpeed;
                }
                else
                {
                    forwardSpeed = 2f;
                }

            ForwardRoll();
            break;
        }
    }

    void DeathMove()
    {
        
         if(!goingDownMessageSound)
         {
             _playerRadio.HelicopterDownRadioMessage();
             Debug.Log("MENSAGEM DE RÁDIO: 808 INDO PARA O CHÃO");
             goingDownMessageSound = true;
         }
        
        
        if(_posY > 0)
        {
            _posY = -1;
        }
        _rb.useGravity = true;
        _objectRotate.enabled = true;
    }

    public void DamageFeedback()
    {
        freezeMove = true;
        
        if(_canReceiveImpact){
            _chockeAudioSource.Play();
            _material.SetColor("_EmissionColor", Color.grey);
            _posY = GameControllerManager.Instance.inputPosY;
            _posZ = GameControllerManager.Instance.inputPosZ; 
    
            while(_impactTime < 0.5f)
            {
                
                _impactTime += Time.deltaTime;
                _rb.position += new Vector3(0, _posY * -1, _posZ * -1) * _impactDamageForce * Time.deltaTime;
            }
           
            _rb.velocity = new Vector3(0,0,0);
            _impactTime = 0;
            
             

            if(yawHelicopter == YawHelicopter.Front)
            {
                transform.rotation = Quaternion.Euler(0,transform.rotation.y,transform.rotation.z);
            }else if(yawHelicopter == YawHelicopter.Left)
            {
                transform.rotation = Quaternion.Euler(0,90f,0);
            }else if(yawHelicopter == YawHelicopter.Right)
            {
                transform.rotation = Quaternion.Euler(0,-90f,0);
            }
           
            _canReceiveImpact = false;
        }
        StartCoroutine(FreezeMoveTime());
    }

    IEnumerator FreezeMoveTime()
    {
        yield return new WaitForSeconds(0.07f);
        _material.SetColor("_EmissionColor", Color.black);
        yield return new WaitForSeconds(0.5f);
        freezeMove = false;
        _canReceiveImpact = true;
        StopCoroutine(FreezeMoveTime());
    }

    public void Pitch()
    {
        if(!_dontPitchOrRoll)
        {
            float _pitchRange = _posZ * _pitch * Time.deltaTime; 
            _pitchRange *= _maxAngle;
            float _pitchClamp = Mathf.Clamp(_pitchRange, _minAngle,_maxAngle);
            transform.rotation = Quaternion.Euler(_pitchClamp,transform.rotation.y,transform.rotation.z);
        } else
        {
            forwardSpeed = 0;
            _posZ = 0;
            transform.rotation = Quaternion.Euler(0,transform.rotation.y,transform.rotation.z);
        }
          
    }

    public void ForwardRoll()
    {
        
        if(!_dontPitchOrRoll)
        {
            float _rollRange = _posZ * _roll * Time.deltaTime; 
            _rollRange *= _maxAngle;
            float _rollClamp = Mathf.Clamp(_rollRange, _minAngle,_maxAngle);
            transform.rotation = Quaternion.Euler(0,90f,_rollClamp);
        } else
        {
            forwardSpeed = 0;
            _posZ = 0;
            transform.rotation = Quaternion.Euler(0,90f,0);
            //Ajustar a distância do colisor do sensor de chão
        }
         
    }


     public void BackwardRoll()
    {
        if(!_dontPitchOrRoll)
        {
            float _rollRange = _posZ * _roll * Time.deltaTime; 
            _rollRange *= _maxAngle;
            float _rollClamp = Mathf.Clamp(_rollRange, _minAngle,_maxAngle);
            transform.rotation = Quaternion.Euler(0,-90f,-_rollClamp);
        } else
        {
            forwardSpeed = 0;
            _posZ = 0;
            transform.rotation = Quaternion.Euler(0,-90f,0);
            //Ajustar a distância do colisor do sensor de chão
        }  
    }
        
    public void TurnLeft()
    {
        if(!_isDeath)
        {
            if(!_dontTurn)
            {

        
                if(yawHelicopter == YawHelicopter.Front)
                {
                    _rotation = 90f;
                    _rotTo = new Vector3(0,_rotation,0);
                    _quaternion = Quaternion.Euler(_rotTo);
                    transform.rotation = _quaternion;
                    yawHelicopter = YawHelicopter.Left;
                }
                else if(yawHelicopter == YawHelicopter.Right)
                {
                    _rotation = 0;
                    _rotTo = new Vector3(0,_rotation,0);
                    _quaternion = Quaternion.Euler(_rotTo);
                    transform.rotation = _quaternion;
                    yawHelicopter = YawHelicopter.Front;
                }
            }
        }
    }

    public void TurnRight()
    {
        if(!_isDeath){

            if(!_dontTurn)
            {
                if(yawHelicopter == YawHelicopter.Front)
                {
                     _rotation = -90f;
                     _rotTo = new Vector3(0,_rotation,0);
                    _quaternion = Quaternion.Euler(_rotTo);
                    transform.rotation = _quaternion;
                    yawHelicopter = YawHelicopter.Right;
                }
                else if(yawHelicopter == YawHelicopter.Left)
                {
                    _rotation = 0;
                    _rotTo = new Vector3(0,_rotation,0);
                    _quaternion = Quaternion.Euler(_rotTo);
                    transform.rotation = _quaternion;
                    yawHelicopter = YawHelicopter.Front;
                }
            } 
        }
    }

    public void OnTriggerStay(Collider col)
    {
        
       if(!_deathFinalImpact)
       {

       
            if(col.tag.Equals("Landing") || col.tag.Equals("Enemy") || col.tag.Equals("NotLanding") || col.tag.Equals("Bounds"))
            {   
                if(_isDeath)
                {
                    _deathFinalImpact = true;
                    isDeathInDown = true;
                    var explosionEffect = _particleExplosion.GetComponent<ParticleSystem>();
                    explosionEffect.Play(); 
                    _rb.useGravity = false;
                    _objectRotate.enabled = false;
                    var _destroyThis = _particleExplosion.GetComponent<PlayerHealthHelicopterFeedback>();
                    _particleAudioSouce.Play();
                    
                    if(GameOptionsManager.Instance._languageState == GameOptionsManager.LanguageGame.English)
                    {
                         _destroyThis.DestroyThisHelicopter("You were shot down");
                    }
                    else if(GameOptionsManager.Instance._languageState == GameOptionsManager.LanguageGame.Portuguese)
                    {
                        _destroyThis.DestroyThisHelicopter("Você foi abatido");
                    }
                    
                    

                }
            }
            else if(col.tag.Equals("Dangers"))
            {
         

                if(_isDeath)
                {
                    _deathFinalImpact = true;
                    isDeathInDown = true;
                    var explosionEffect = _particleExplosion.GetComponent<ParticleSystem>();
                    explosionEffect.Play(); 
                    _rb.useGravity = false;
                    _objectRotate.enabled = false;
                    var _destroyThis = _particleExplosion.GetComponent<PlayerHealthHelicopterFeedback>();
                    
                    
                    
                    if(GameOptionsManager.Instance._languageState == GameOptionsManager.LanguageGame.English)
                    {
                         _destroyThis.DestroyThisHelicopter("You were shot down");
                    }
                    else if(GameOptionsManager.Instance._languageState == GameOptionsManager.LanguageGame.Portuguese)
                    {
                        _destroyThis.DestroyThisHelicopter("Você foi abatido");
                    }

                    
                    if(col.GetComponent<DangersTrigger>() != null)
                    {       
                        col.GetComponent<DangersTrigger>().enabled = true; 
                    }

                }
            }
        }
    }


    public enum YawHelicopter
    {
        Left,
        Right,
        Front
    }
    
}
