using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameEventsManager : MonoBehaviour
{
    /*------------------------Singleton Design Pattern---------------------------*/

    private static GameEventsManager _Instance;
    PlayerLife _playerLife;
    UILifeBar _uILifeBar;
    PlayerHealthHelicopterFeedback _playerHealthHelicopterFeedback;
    PlayerHostageList _playerHostageList;
    UIHostageCounter _uIHostageCounter;
    BaseHostageList _baseHostageList;
    UIHostageSavedInBaseCounter _uiHostageSavedInBaseCounter;
    PlayerUseItems _playerUseItems;
    UIItem _uiItem;
    RepairHelicopter _repairHelicopter;
    UIRepairHelicopter _uIRepairHelicopter;
    GameDataManager _gameDataManager;
    UILifeCounter _uILifeCounter;
    UIAllHostagesStage _uIAllHostagesStage;
    
    public static GameEventsManager Instance
    {
        get
        {
            _Instance = FindObjectOfType<GameEventsManager>();
            return _Instance;

        }

    }

    /*-----------------------------------------------------------------------*/
    
    void Awake()
    {
        _playerHealthHelicopterFeedback = GameObject.Find("WFX_ExplosiveSmoke Small").GetComponent<PlayerHealthHelicopterFeedback>(); 
        _playerLife = GameObject.Find("PlayerHelicopterPivot").GetComponent<PlayerLife>();
        _playerUseItems = GameObject.Find("PlayerHelicopterPivot").GetComponent<PlayerUseItems>(); 
        _uiItem = GameObject.Find("CurrentItem").GetComponent<UIItem>(); 
        _uILifeBar = GameObject.Find("LifeBar").GetComponent<UILifeBar>();
        _playerHostageList = GameObject.Find("PlayerHelicopterPivot").GetComponent<PlayerHostageList>(); 
        _uIHostageCounter = GameObject.Find("HostageInHelicopterCount").GetComponent<UIHostageCounter>();
        _baseHostageList = GameObject.Find("BasePivot").GetComponent<BaseHostageList>();
        _uiHostageSavedInBaseCounter = GameObject.Find("Missions").GetComponent<UIHostageSavedInBaseCounter>();
        _repairHelicopter = GameObject.Find("Mechanic").GetComponent<RepairHelicopter>();
        _uIRepairHelicopter = GameObject.Find("RepairImage").GetComponent<UIRepairHelicopter>();
        _gameDataManager = GameObject.Find("GameData").GetComponent<GameDataManager>();
        _uILifeCounter = GameObject.Find("LifeCounter").GetComponent<UILifeCounter>();
        _uIAllHostagesStage = GameObject.Find("AllHostagensInStage").GetComponent<UIAllHostagesStage>();
        
        _gameDataManager.onPlayerLifeCounterChange += _uILifeCounter.LifeCounterStatus; 
        _gameDataManager.onHostageStageCounter += _uIAllHostagesStage.HostagesStageCounter; 
        _gameDataManager.onTargetsCounter += _uiHostageSavedInBaseCounter.TargetsDestroyedCounter;
        _playerLife.onPlayerLifeChange +=_playerHealthHelicopterFeedback.HealthHelicopterFeedback;
        _playerLife.onPlayerLifeChange += _uILifeBar.HealthStatus;
        _playerHostageList.onHostageInHelicopter += _uIHostageCounter.HostageCounter;
        _baseHostageList.onHostageInBase += _uiHostageSavedInBaseCounter.HostageInBaseCounter;
        _playerUseItems._onItemCollectedHandler += _uiItem.OnItemCollected; 
        _repairHelicopter.onRepaired += _uIRepairHelicopter.OnRepairedUI; 

    }

}
