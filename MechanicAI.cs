using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MechanicAI : MonoBehaviour
{
    public MechanicState state; 
    GoToGameObject _targetGameObject;
    Animator _animator;
    int _animIndex;
    FloorTrigger _maintenanceTrigger;
    MechanicTrigger _isRepairingTrigger;

    [SerializeField]
    [Header("Destinos para o Mecânico")]
    Transform[] _targets;
    RepairHelicopter _repairHelicopter;

    GameObject _playerHelicopter;

    
    
    
    void Awake()
    {
        _repairHelicopter = GetComponent<RepairHelicopter>();
        _animator = GetComponent<Animator>();
        _targetGameObject = GetComponent<GoToGameObject>();
        
        if(GameObject.Find("PlayerHelicopterPivot") != null)
        {
            _playerHelicopter = GameObject.Find("PlayerHelicopterPivot");
            _targets[0] = GameObject.Find("PlayerHelicopterPivot").transform;
        }
        
        _targets[1] = GameObject.Find("BaseWp").transform;
       

        if(GameObject.Find("MaintenanceTrigger") != null)
        {
            _maintenanceTrigger = GameObject.Find("MaintenanceTrigger").GetComponent<FloorTrigger>();
            _isRepairingTrigger = GetComponent<MechanicTrigger>();
        }
    }
    void Start()
    {
        transform.position = _targets[1].transform.position; 
         _animIndex = 0;
        _animator.SetInteger("AnimIndex", _animIndex);
        state = MechanicState.Idle;
    }

    void Update()
    {
        
        switch(state)
        {
            case MechanicState.Idle:
            if(_maintenanceTrigger.isGrounded)
            {
                if(_repairHelicopter.getPlayerLife < _repairHelicopter.getPlayerMaxLife)
                {
                    if(_repairHelicopter.limitRepairing > 0)
                    {
                         state = MechanicState.GoToRepair; 
                    }
                }
                
            }
            _animIndex = 0;
            break;

            case MechanicState.GoToRepair:
            _targetGameObject.WalkingToGameObject(_targets[0]);

            if(_playerHelicopter.activeSelf.Equals(false))
            {
                _maintenanceTrigger.isGrounded = false;
            }
            
            
            if(!_maintenanceTrigger.isGrounded || _repairHelicopter.getPlayerLife >= _repairHelicopter.getPlayerMaxLife)
            {
                state = MechanicState.GoToBase;  
            } 
            else if(_maintenanceTrigger.isGrounded && _repairHelicopter.getPlayerLife < _repairHelicopter.getPlayerMaxLife)
            {
                if(_isRepairingTrigger.isRepairing)
                {
                  state = MechanicState.Repair;
                }
            }
            
            _animIndex = 1;
            break;

            case MechanicState.Repair:
            _repairHelicopter.isRepairingHelicopter = true;

            if(_playerHelicopter.activeSelf.Equals(false))
            {
                _maintenanceTrigger.isGrounded = false;
            }
            
            if(!_isRepairingTrigger.isRepairing || !_maintenanceTrigger.isGrounded)
            {
                _repairHelicopter.isRepairingHelicopter = false;
                state = MechanicState.GoToBase;  
            }
            _animIndex = 2;
            break;

            case MechanicState.GoToBase:

            _animIndex = 1; 
            _targetGameObject.WalkingToGameObject(_targets[1]);
            
            
            if(_maintenanceTrigger.isGrounded)
            {
                if(_repairHelicopter.getPlayerLife < _repairHelicopter.getPlayerMaxLife)
                {
                    if(_repairHelicopter.limitRepairing > 0)
                    {
                         state = MechanicState.GoToRepair; 
                    }
                    
                }
            }
            
            if(Vector3.Distance(transform.position, _targets[1].position ) < 0.1f)
            {
                transform.Rotate(0,-90,0);
                state = MechanicState.Idle; 
            }
            break;
        }

        _animator.SetInteger("AnimIndex", _animIndex);
    }

    public enum MechanicState
    {
         Idle = 1,
         GoToRepair = 2,
         Repair = 3,
         GoToBase = 4, 
    }

}
