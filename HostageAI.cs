using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HostageAI : MonoBehaviour
{
    [SerializeField]
    [Header("Estado Atual")]
    public HostageState state;

    int _randomState, _currentState, _currentDir;

    [SerializeField]
    [Header("Seletor de Animação")]
    int _animIndex;

    [SerializeField]
    [Header("Tempo Máximo")]
    float _maxTimeToChangeState;

    [SerializeField]
    [Header("Tempo Decorrido")]
    float _t;

    bool getNewTime, _isRotate;

    Waypoints _waypoints;

    Animator _animator;

    GoToGameObject _targetGameObject;

    [SerializeField]
    [Header("Destinos para o Refém")]
    Transform[] _targets;

    [SerializeField]
    [Header("Spawn Inicial do Hostage")]
    Transform _spawnInThisPosition;
    
    public FloorTrigger floorTrigger;

    HostageTrigger _hostageTrigger;
    
    Life lifeCheck;

    Collider _collider;

    TimeToInative _timeToinative;

    bool _decreaseStageHostage;

    [Header("Passar aqui o GameObject Pai")]
    public GameObject _parentGameObject;

    PlayerHostageList _playerHostageList;

    [Header("Som de morte do soldado")]
    [SerializeField]
    AudioClip[] _audioClip;

    [SerializeField]
    [Header("Passar aqui o tocador de som da morte do soldado")]
    AudioSource _audioSource;

    GameObject _playerHelicopter;

    
    
    void Awake()
    {
         if(GameObject.Find("PlayerHelicopterPivot") != null)
         {
            _playerHelicopter = GameObject.Find("PlayerHelicopterPivot"); 
            _playerHostageList = GameObject.Find("PlayerHelicopterPivot").GetComponent<PlayerHostageList>();
            _targets[0] = GameObject.Find("PlayerHelicopterPivot").transform;
         }
        
        _timeToinative = GetComponent<TimeToInative>();
        _collider = GetComponent<Collider>();
        _hostageTrigger = GetComponent<HostageTrigger>();
        lifeCheck = GetComponent<Life>();
        _animator = GetComponent<Animator>();
        _waypoints = GetComponent<Waypoints>();
        _targetGameObject = GetComponent<GoToGameObject>();
        _targets[1] = GameObject.Find("BasePivot").transform;
        _audioSource = GetComponent<AudioSource>();
    }
    
    void OnEnable()
    {
        
     
        if(this.gameObject.tag.Equals("Hostage"))
        {
            transform.position = _spawnInThisPosition.transform.position;
        }


        if(_hostageTrigger.hostageOnTheWater)
        {
             state = HostageState.Treading;   
        }
        else
        {
            state = HostageState.WalkAround;
        }
        
    }

    void Update()
    {


        if(_hostageTrigger.hostageOnTheWater)
        {
             state = HostageState.Treading;   
        }
     
        
        switch(state)
        {
            case HostageState.WalkAround:
            _isRotate = false;
            _animIndex = 0;
            _currentDir = _waypoints.WalkingBetweenWaypoints();

            if(lifeCheck.life <= 0)
            {

                 state = HostageState.Death;
                
            } else
            {
                if(!floorTrigger.isGrounded)
                {
                    if(state != HostageState.GoToBase)
                    {
                         GetNewRandomState();
                    }
               
                } else if (floorTrigger.isGrounded)
                {
                    if(state != HostageState.GoToBase)
                    {
                        if(!_playerHostageList.fullHelicopter)
                        {
                            state = HostageState.GoToHeli;
                        }
                        else if(_playerHostageList.fullHelicopter)
                        {
                            GetNewRandomState();
                        }
                    }

                }
            }
            break;
            
            case HostageState.Help:
            _animIndex = 2;
            RotateHostage();
            
            if(lifeCheck.life <= 0)
            {
                state = HostageState.Death;

            } else
            {
                if(!floorTrigger.isGrounded)
                {
                    if(state != HostageState.GoToBase)
                    {
                        GetNewRandomState();
                    }
                } else if (floorTrigger.isGrounded)
                {
                    if(state != HostageState.GoToBase)
                    {
                        if(!_playerHostageList.fullHelicopter)
                        {
                            state = HostageState.GoToHeli;
                        }
                        else if(_playerHostageList.fullHelicopter)
                        {
                            GetNewRandomState();
                        }
                    }
             
                }
            }
            break;
            
            case HostageState.GoToHeli:
           
            _animIndex = 0;
            _targetGameObject.WalkingToGameObject(_targets[0]);
            
            if(_playerHelicopter.activeSelf.Equals(false))
            {
                floorTrigger.isGrounded = false;
            }
            
            if(lifeCheck.life <= 0)
            {
                state = HostageState.Death;
            } else
            {
                if(!floorTrigger.isGrounded || _playerHostageList.fullHelicopter)
                {
                    if(state != HostageState.GoToBase)
                    {
                        state  = HostageState.WalkAround;
                    }
                    
                } 
            }
            break;
            
            case HostageState.GoToBase:
            _animIndex = 0;
            _targetGameObject.WalkingToGameObject(_targets[1]);
            if(lifeCheck.life <= 0)
            {
                state = HostageState.Death;
            }
            break;

            case HostageState.Death:
            
            if(!_decreaseStageHostage)
             {
                //var audioIndex = Random.Range(0, _audioClip.Length);
               // _audioSource.PlayOneShot(_audioClip[audioIndex]);
                GameDataManager.Instance.DecreaseHostageCounter();
                _decreaseStageHostage = true;
             }
             
             _collider.enabled = false;
            _animIndex = 3;
            StartCoroutine(_timeToinative.InativeGameObject(5f, _parentGameObject));
            break;

            case HostageState.Treading:
            _animIndex = 4;
            if(lifeCheck.life <= 0)
            {
                state = HostageState.Death;
            }
            break;

        }

        _animator.SetInteger("AnimIndex", _animIndex);
    }

 
    public void RotateHostage()
    {
        if(!_isRotate){
            if(_currentDir == -1){
                  transform.Rotate(0,-90,0);
                 _isRotate = true;
            } else if(_currentDir == 1)
            {
                transform.Rotate(0,90,0);
                 _isRotate = true;
            }
        }
    }

    public void GetNewRandomState()
    {
        
        _t += Time.deltaTime;
        if(!getNewTime)
        {
            _maxTimeToChangeState = Random.Range(1,3);
            getNewTime = true;
        }
         
        if(_t >= _maxTimeToChangeState)
        {
            _randomState = Random.Range(1,10);
            _currentState = _randomState < 5 ? 1 : 2; 
 
            state = (HostageState)_currentState;
            _t = 0;
             getNewTime = false;
        }
    }


    public enum  HostageState
    {
        WalkAround = 1,
        Help = 2,
        GoToHeli = 3,
        GoToBase = 4,
        Treading = 5,
        Climbing = 6,
        Death = 7
    }
}
