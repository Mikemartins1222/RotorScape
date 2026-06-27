using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RepairHelicopter : MonoBehaviour
{
  [Header("Tempo de Reparo do Helicóptero")]
  [SerializeField]
  float _repairTimeInterval;
  
  float _time;
  
  PlayerLife _playerLife; 
  
  public float getPlayerLife, getPlayerMaxLife;
  
  [Header("Setar Limite máximo de concerto")]
  public float limitRepairing;
  
  public bool isRepairingHelicopter;
  
  MechanicAI _mechanicAI;

  public delegate void OnRepairHandler(bool showRepairIcon);
  public OnRepairHandler onRepaired;

  AudioSource _audioSource; 




  void Awake()
  {
      _playerLife = GameObject.Find("PlayerHelicopterPivot").GetComponent<PlayerLife>();
      _mechanicAI = GetComponent<MechanicAI>();
      _audioSource = GetComponent<AudioSource>();
  }

    void Update()
  {
    getPlayerLife = _playerLife.life;
    getPlayerMaxLife = _playerLife.maxLife; 

    if(isRepairingHelicopter)
    {
        onRepaired?.Invoke(true);
        RepairingHelicopter(_repairTimeInterval);
        
    } else if(!isRepairingHelicopter)
    {
        onRepaired?.Invoke(false);
    }

  }

    public void RepairingHelicopter(float _repairTimeInterval)
    {
  
        _time += Time.deltaTime;

        if(_time > _repairTimeInterval)
        {

            
            if(limitRepairing > 0 && getPlayerLife < getPlayerMaxLife)
            {
               _playerLife.IncreaseLife(50);
                limitRepairing -= 50f;
                _audioSource.Play();

            }else  if(limitRepairing <= 0 || getPlayerLife >= getPlayerMaxLife)
            {
              isRepairingHelicopter = false;
              _mechanicAI.state = MechanicAI.MechanicState.GoToBase;

            }

          _time = 0;
          
        }
    
    }
}
