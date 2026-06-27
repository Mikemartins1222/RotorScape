using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIHostageSavedInBaseCounter : MonoBehaviour
{
    [SerializeField]
    [Header("1 - Reféns 2 - Alvos")]
    Text[] text;

    int _tempTotalTargets, _totalDestroyedTargets;

    
    GameMissionManager _gameMissionManager;
    void Awake()
    {
        _gameMissionManager = GameObject.Find("GameMission").GetComponent<GameMissionManager>();
    }

    void Start()
    {
        //O targets destroyied só aparecerá quando na missão, houver tal
        //criar método para isso
        _totalDestroyedTargets = 0;
        
                if(GameOptionsManager.Instance._languageState == GameOptionsManager.LanguageGame.English)
                {
                     text[0].text = ($"Hostages Saved:  0/{_gameMissionManager.totalRescueHostage.ToString()}");
                }
                else if(GameOptionsManager.Instance._languageState == GameOptionsManager.LanguageGame.Portuguese)
                {
                     text[0].text = ($"Reféns Salvos:  0/{_gameMissionManager.totalRescueHostage.ToString()}");
                }
        
       
        
        if(GameDataManager.Instance.missionTargets.Count != 0)
        {
             _tempTotalTargets = GameDataManager.Instance.missionTargets.Count;
             
                if(GameOptionsManager.Instance._languageState == GameOptionsManager.LanguageGame.English)
                {
                     text[1].text = ($"Destroyed Targets:  0/{_tempTotalTargets.ToString()}");
                }
                else if(GameOptionsManager.Instance._languageState == GameOptionsManager.LanguageGame.Portuguese)
                {
                     text[1].text = ($"Alvos Destruídos:  0/{_tempTotalTargets.ToString()}");
                }
             
             
             
             
             
        }
        else
        {
             text[1].enabled = false;
        }
       
    }

    public void HostageInBaseCounter(int hostageCount)
    {
        
        
                if(GameOptionsManager.Instance._languageState == GameOptionsManager.LanguageGame.English)
                {
                      text[0].text = ($"Hostages Saved:  {hostageCount.ToString()}/{_gameMissionManager.totalRescueHostage.ToString()}");
                }
                else if(GameOptionsManager.Instance._languageState == GameOptionsManager.LanguageGame.Portuguese)
                {
                    text[0].text = ($"Reféns Salvos:  {hostageCount.ToString()}/{_gameMissionManager.totalRescueHostage.ToString()}");
                }
        
       
    }

    public void TargetsDestroyedCounter()
    {
        Debug.Log("INCREMENTAR OBJETO DESTRUÍDO");
        _totalDestroyedTargets++;
        

            if(GameOptionsManager.Instance._languageState == GameOptionsManager.LanguageGame.English)
            {
                     text[1].text = ($"Destroyed Targets:  {_totalDestroyedTargets}/{_tempTotalTargets}");
            }
            else if(GameOptionsManager.Instance._languageState == GameOptionsManager.LanguageGame.Portuguese)
            {
                    text[1].text = ($"Alvos Destruídos:  {_totalDestroyedTargets}/{_tempTotalTargets}");
            }
        
        
        
        
    }
}
