using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameMissionManager : MonoBehaviour
{
    [Header("Passar o estágio atual como último jogado")]
    public int setCurrentStage;
    
    [Header("Quantidade de Reféns para salvar")]
    public int totalRescueHostage;
    
    [Header("Objetivos Cumpridos")]
    public bool allHostagesRescued, allTargetsDestroyied, changeGameStatus;

    public MissionObject missionObject;

    PlayerHealthHelicopterFeedback _playerHealthHelicopterFeedback;
    PlayerRadio _playerRadio;
    bool _helicopterMessage;


    void Awake()
    {
        totalRescueHostage = missionObject.scriptableTotalRescueHostage;
        _playerHealthHelicopterFeedback = (PlayerHealthHelicopterFeedback)FindObjectOfType(typeof(PlayerHealthHelicopterFeedback)); 
        _playerRadio = (PlayerRadio)FindObjectOfType(typeof(PlayerRadio));  
    }

    void Start()
    {
        PlayerPrefs.SetInt("TempCurrentStage", setCurrentStage);
        allHostagesRescued = false;
        allTargetsDestroyied = false;
        changeGameStatus = false;
        totalRescueHostage = missionObject.scriptableTotalRescueHostage;
        GameDataManager.Instance.hostagesInStage = missionObject.scriptableHostagesInStage;
        GameDataManager.Instance.minHostageSaves = missionObject.scriptableMinHostageSaves;

    }

    void Update()
    {
        TargetsDestroyed();

        if(GameDataManager.Instance.hostagesInStage < GameDataManager.Instance.minHostageSaves)
        {
            if(!changeGameStatus)
            {
                
                if(GameOptionsManager.Instance._languageState == GameOptionsManager.LanguageGame.English)
                {
                    StartCoroutine(_playerHealthHelicopterFeedback.DeathTime("many hostages died"));
                }
                else if(GameOptionsManager.Instance._languageState == GameOptionsManager.LanguageGame.Portuguese)
                {
                     StartCoroutine(_playerHealthHelicopterFeedback.DeathTime("Muitos Reféns Morreram"));
                }
               
                _playerRadio.HelicopterManyHostagesDiedRadioMessage();
                Debug.Log("MENSAGEM DE RÁDIO: MUITOS REFÉNS MORRERAM");
                changeGameStatus = true;
            }
            
        }
        
        if(allHostagesRescued && allTargetsDestroyied)
        {
            if(!changeGameStatus)
            {
                if(GameStateManager.Instance.State != GameStateManager.GameState.Lose)
                {
                    MissionComplete();
                }
                
                changeGameStatus = true;
            }
            
        }
    }

    void TargetsDestroyed()
    {
        if(GameDataManager.Instance.missionTargets.Count.Equals(0))
        {
            
            if(!_helicopterMessage)
            {
                //_playerRadio.HelicopterAllTargetsDestroyedRadioMessage();
                //Debug.Log("MENSAGEM DE RÁDIO: TODOS OS ALVOS FORAM ABATIDOS");
                _helicopterMessage = true;
            }
    
            allTargetsDestroyied = true;
        }
    }
    
    void MissionFailed()
    {
        GameStateManager.Instance.State = GameStateManager.GameState.Lose;
    }
    
    void MissionComplete()
    {
        GameStateManager.Instance.State = GameStateManager.GameState.Win;
    }
}
