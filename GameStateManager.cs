using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    /*------------------------Singleton Design Pattern---------------------------*/

    private static GameStateManager _Instance;
   

    
    public GameState State;
    public int indexToNextStage;
    
    public MissionObject _missionObject;

    AudioSource _engineHelicopterSound;

    UIMissionFeedBack _uIMissionFeedBack;

    bool _isStartedWinCoroutine, _isAlreadyDecreaseLife;

    PlayerRadio _playerRadio;

    [Header("Setar se essa versão do Game é a Demo")]
    public bool isDemoVersion, isResetPlayerprefsParam;

    PlayerMove playerMove;

    //bool freezeMoveChangeStatus;



    public static GameStateManager Instance
    {
        get
        {
            _Instance = FindObjectOfType<GameStateManager>();
            return _Instance;


        }


    }

    /*-----------------------------------------------------------------------*/
    
    
    void Awake()
    {
          
          playerMove = (PlayerMove)FindObjectOfType(typeof(PlayerMove));
          _engineHelicopterSound = GameObject.Find("PlayerHelicopterPivot").GetComponent<AudioSource>();
          _uIMissionFeedBack = GameObject.Find("WinOrLoseFeedBack").GetComponent<UIMissionFeedBack>();
          _playerRadio = (PlayerRadio)FindObjectOfType(typeof(PlayerRadio));   

    }
    
    void Start()
    {   
       
       
       if(!isDemoVersion)
       {
         indexToNextStage = _missionObject.scriptableUnlockNextStageIndex;
       }
       else if(isDemoVersion)
       {
         indexToNextStage = 0;
       }
       
       
       State = GameState.BlockedControls;
    }

   
    void Update()
    {
            
            if(Input.GetKeyDown("m"))
            {
                if(!isResetPlayerprefsParam)
                {
                    PlayerPrefs.SetInt("TempCurrentStage", 0);
                    PlayerPrefs.SetInt("UnlockStages", 0);
                    PlayerPrefs.SetInt("PlayerLifes", 10);
                    Debug.Log("Resetar Parâmetros");
                    isResetPlayerprefsParam = true;
                }
                
            }
            
        
        switch(State)
        {
            case GameState.Run:
            
            GameInterfaceManager.Instance.DisablePauseInterface();
            
            
            if(GameControllerManager.Instance.isPaused)
            {
                State = GameState.Pause;
                _engineHelicopterSound.Stop();
                GameControllerManager.Instance.isPaused = false;
            }
            
            break;

            case GameState.Pause:
            GameInterfaceManager.Instance.PauseInterface();
            if(GameControllerManager.Instance.isPaused)
            {
                State = GameState.Run;
                _engineHelicopterSound.Play();
                GameControllerManager.Instance.isPaused = false;
            }

            break;

            case GameState.BlockedControls:
            
            playerMove.freezeMove = true;
            GameInterfaceManager.Instance.ScreenFadeTransition();

            break;

            case GameState.Lose:
           
            if(!_isAlreadyDecreaseLife)
            {
                
                StartCoroutine(LoseCoroutine());
                _isAlreadyDecreaseLife = true;
            }
            
            break;

            case GameState.Win:
            
            if(PlayerPrefs.GetInt("UnlockStages") < indexToNextStage)
            {
                
                PlayerPrefs.SetInt("UnlockStages", indexToNextStage);
            }
            
            if(!_isStartedWinCoroutine)
            {   
                 StartCoroutine(WinCoroutine());
                 _isStartedWinCoroutine = true;
            }
           
            break;

        }
       
    }

    public IEnumerator LoseCoroutine()
    {
        yield return new WaitForSeconds(4f);
        GameInterfaceManager.Instance.LoseInterface();
    }

    public IEnumerator WinCoroutine()
    {
        
           if(GameOptionsManager.Instance._languageState == GameOptionsManager.LanguageGame.English)
            {
                    StartCoroutine(_uIMissionFeedBack.WinFeedbackMessage("Mission Complete"));
            }
            else if(GameOptionsManager.Instance._languageState == GameOptionsManager.LanguageGame.Portuguese)
            {
                    StartCoroutine(_uIMissionFeedBack.WinFeedbackMessage("Missão Cumprida"));
            }
        
        
        _playerRadio.HelicopterCompleteMissionRadioMessage();
        Debug.Log("MENSAGEM DE RÁDIO: MISSÃO COMPLETA");
        yield return new WaitForSeconds(4f);
        GameInterfaceManager.Instance.WinInterface();
        
    }


    public enum GameState
    {
        Run,
        Pause,
        BlockedControls,
        Lose,
        Win
    }
}
