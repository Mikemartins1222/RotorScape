using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerUseItems : MonoBehaviour
{
    
    PlayerItemList _playerItemList;

    int _currentItemIndex; 

    string _itemName;

    PlayerLife _playerLife;

    PlayerMove _playerMove;

    [Header("Sensor de aterramento")]
    public PlayerHelicopterRaycast _playerHelicopterRaycast;

    public GameObject _flaresPrefab;
    public GameObject _bombPrefab;
    public GameObject _rocketPrefab;
    public GameObject _seekerMissilePrefab;
    public GameObject _artilleryBombPrefab;
    public GameObject _airDropPrefab;
    
    [SerializeField]
    [Header("Alcance detecção")]
    float _rangeEnemy;

    public Transform[] artilleryPositions;
    public int _artilleryPositionIndex, _dropAirSupplyPositionIndex, _tempDropAirSupplyPositionIndex, _maxArtilleryBomb, _artilleryBombCounter;
    public bool  _isArtilleyInUse;
    public float _t;
    public float _timeForNextBomb;
    AudioSource _audioSource;
    
    [SerializeField]
    [Header("Sons referente aos itens")]
    AudioClip[] _audioClips;

    
    //Events -------------------------------------------
    public delegate void OnItemCollectedHandler(int count, string pathIcon);
    public OnItemCollectedHandler _onItemCollectedHandler;
    void Awake()
    {
        _playerMove = GetComponent<PlayerMove>();
        _playerItemList = GetComponent<PlayerItemList>();
        _playerLife = GetComponent<PlayerLife>();
        _audioSource = GameObject.Find("ItemsInHelicopter").GetComponent<AudioSource>();
    }

    void Start()
    {
        _currentItemIndex = 0;
        _maxArtilleryBomb = 4;  
        _artilleryBombCounter = 0;
        _isArtilleyInUse = false;
    }
    void Update()
    {

        if(GameControllerManager.Instance.isSwitchItem)
        {
            Debug.Log($"TROCOU ITEM");
            SwitchCurrentItem();
            GameControllerManager.Instance.isSwitchItem = false;
        }

        if(GameControllerManager.Instance.isUsingItem)
        {
            Debug.Log($"USAR ITEM");
            if(_playerItemList.items.Count > 0)
            {
                UseCurrentItem();
            }
            else
            {
                _audioSource.PlayOneShot(_audioClips[0]);
            }
            
            GameControllerManager.Instance.isUsingItem = false;
        }

        ArtilleryInUse();
    }

    void UseCurrentItem()
    {
       
        _itemName = _playerItemList.items[_currentItemIndex].nameItem;
        Debug.Log($"USANDO ITEM{_itemName}");
        
        switch(_itemName)
        {

            case "Flares":
            if(_playerItemList.items[_currentItemIndex].count > 0)
            {
               if(!_playerLife.isDeath)
               {
                    if(!_playerHelicopterRaycast._isInFloor)
                    {
                        Instantiate(_flaresPrefab, transform.position, Quaternion.identity); 
                        DecreaseItem();
                        UpdateUIItem();
                    }
                 
               } 
            }
            else
            {
                 _audioSource.PlayOneShot(_audioClips[0]);
            }
            break;
            
            case "Bomb":
            if(_playerItemList.items[_currentItemIndex].count > 0)
            {
               if(!_playerLife.isDeath)
               {
                 
                    if(!_playerHelicopterRaycast._isInFloor)
                    {
                        Instantiate(_bombPrefab, transform.position, Quaternion.identity); 
                        DecreaseItem(); 
                        UpdateUIItem();
                    }
                        
                 }
                
            } 
            
            else
            {
                 _audioSource.PlayOneShot(_audioClips[0]);
            }
            break;
            
            case "SeekerMissile":
            if(_playerItemList.items[_currentItemIndex].count > 0)
            {
               if(!_playerLife.isDeath)
               {
                 
                 if(SeekerMissileTargetEnable())
                 {
                    var _playerMissilesInActive = GameObject.FindGameObjectsWithTag("PlayerSeekerMissile");
                    Debug.Log($"Quantos mísseis do player existem na cena?: {_playerMissilesInActive.Count()}");

                    if(_playerMissilesInActive.Count() == 0)
                    {
                        if(!_playerHelicopterRaycast._isInFloor)
                        {
                            Instantiate(_seekerMissilePrefab, transform.position, Quaternion.identity); 
                            DecreaseItem(); 
                            UpdateUIItem();
                        }

                    }
                     
                 }
               
               } 
            }
            else
            {
                 _audioSource.PlayOneShot(_audioClips[0]);
            }
            break;
            
            case "Rocket":
            if(_playerItemList.items[_currentItemIndex].count > 0)
            {
               if(!_playerLife.isDeath)
               {
                    if(_playerMove.yawHelicopter == PlayerMove.YawHelicopter.Left ||
                    _playerMove.yawHelicopter == PlayerMove.YawHelicopter.Right)
                    {
                        Vector3 rocketDir = new Vector3(transform.position.x, transform.position.y + 1f, transform.position.z);
                        Instantiate(_rocketPrefab, rocketDir, Quaternion.identity); 
                        DecreaseItem();
                        UpdateUIItem();
                    }
               }  
            }
            else
            {
                 _audioSource.PlayOneShot(_audioClips[0]);
            }
            break;
            

            case "Artillery":
            if(_playerItemList.items[_currentItemIndex].count > 0)
            {
               if(!_playerLife.isDeath)
               {
                 // Se a artilharia já estiver em uso, não permitir o uso
                    _isArtilleyInUse = true;
                    DecreaseItem(); 
                    UpdateUIItem();
                
               } 
            }
            else
            {
                 _audioSource.PlayOneShot(_audioClips[0]);
            }
            break;
            
            case "AirSupply":
            if(_playerItemList.items[_currentItemIndex].count > 0)
            {
                if(!_playerLife.isDeath)
               {
                 DropAirSupply();
                 DecreaseItem(); 
                 UpdateUIItem();
               } 
            }
            else
            {
                 _audioSource.PlayOneShot(_audioClips[0]);
            }
            break;

        }

    }

      void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _rangeEnemy);
    }

    void DropAirSupply()
    {
        //Fazer um while que repetirá enquanto a posição sorteada for igual a ultima usada
        _dropAirSupplyPositionIndex = Random.Range(0, artilleryPositions.Length);
        Vector3 dropDir = new (0.004796362f, artilleryPositions[_dropAirSupplyPositionIndex].transform.position.y + 4f, artilleryPositions[_dropAirSupplyPositionIndex].transform.position.z);    
        Instantiate(_airDropPrefab, dropDir, Quaternion.identity);
    }


    void ArtilleryInUse()
    {
        if(_isArtilleyInUse)
        {
            _timeForNextBomb = Random.Range(1f, 2f);
            _t += Time.deltaTime;
            
            if(_t > _timeForNextBomb)
            {

                if( _artilleryBombCounter < _maxArtilleryBomb)
                {
                    
                    _artilleryBombCounter ++;
                    _t = 0;
                    _timeForNextBomb = 0;
                    _artilleryPositionIndex = Random.Range(0, artilleryPositions.Length); 
                    Instantiate(_artilleryBombPrefab, artilleryPositions[_artilleryPositionIndex].transform.position, Quaternion.identity);
                }
                else
                {
                    _artilleryBombCounter = 0;
                    _t = 0;
                    _timeForNextBomb = 0;
                    _isArtilleyInUse = false;
                }
            }   
        }
    }
    bool SeekerMissileTargetEnable()
    {
        var allEnemies = GameObject.FindGameObjectsWithTag("Enemy");
         
         for(int i= 0; i < allEnemies.Length; i++)
         {
           if(Vector3.Distance(allEnemies[i].transform.position, transform.position) <= _rangeEnemy)
           {
                //Verificar se a classe Life é != de nulo
                if(allEnemies[i].GetComponent<Life>().npcType == Life.NPCType.Machine)
                {
                     return true;
                }
               
           }
         }
        
        return false;
    }

    void UpdateUIItem()
    {
         _onItemCollectedHandler?.Invoke(_playerItemList.items[_currentItemIndex].count, _playerItemList.items[_currentItemIndex].uiPath);
         //_audioSource.PlayOneShot(_audioClips[1]);
    }

    void DecreaseItem()
    {
        _playerItemList.items[_currentItemIndex].count--;
    }

    public void FirstItem()
    {
        if(_playerItemList.items.Count == 1)
        {
             _onItemCollectedHandler?.Invoke(_playerItemList.items[0].count, _playerItemList.items[0].uiPath);
             _audioSource.PlayOneShot(_audioClips[1]);
        }
        else if(_playerItemList.items.Count > 1)
        {
            UpdateUIItem();
            _audioSource.PlayOneShot(_audioClips[1]);
        }
    }
    
    void SwitchCurrentItem()
    {
       if(_playerItemList.items.Count != 0) 
       {
          if(_currentItemIndex < _playerItemList.items.Count-1)
            {
                _currentItemIndex++;
            } 
            else if (_playerItemList.items.Count-1 == _currentItemIndex) 
            {
                _currentItemIndex = 0;
            }

            var currentItem = _playerItemList.items[_currentItemIndex];
            _onItemCollectedHandler?.Invoke(currentItem.count, currentItem.uiPath);
            Debug.Log($"Qual Item Está?{_currentItemIndex}");
       }
         
    }

    enum ItemState
    {
        Flare = 0,
        Bomb = 1,
        SeekerMissile = 2, 
        AirRocket = 3,
        MachineGun = 4, 
        Artillery = 5,
        AirSupply = 6  

    }
}
