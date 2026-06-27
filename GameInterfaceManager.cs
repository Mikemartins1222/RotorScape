using System.Collections;
using System.Collections.Generic;
//using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using UnityEngine.EventSystems;
using Unity.VisualScripting;

public class GameInterfaceManager : MonoBehaviour
{
    /*------------------------Singleton Design Pattern---------------------------*/

    private static GameInterfaceManager _Instance;
    [Header("Telas de Jogo")]
    public GameObject _loseScreen;
    public GameObject _pauseScreen;
    public GameObject _winScreen; 
    public GameObject _gameOverScreen; 
    public GameObject _chooseStageScreen;
    public GameObject _loadingStageScreen;
    public GameObject _menuScreen;
    public GameObject _controlsScreen;
    public GameObject _optionsScreen;

    public InterfaceGameScene interfaceGameScene;

    public EventSystem eventSystem;

    public MenuScreens _stateMenuScreen;

    public AudioSource audioSource;
    
    [Header("Sons da UI para aceitar")]
    public AudioClip audioClip;

     float  _tempTime;

     [Header("Tela de transição escura")]
     [SerializeField]
     Image blackTransitionImage;

     PlayerMove playerMove;

    Scene _scene;

    DontDestroyBetweenScenes _dontDestroyBetweenScenes;

    

    public static GameInterfaceManager Instance
    {
        get
        {
            _Instance = FindObjectOfType<GameInterfaceManager>();
            return _Instance;

        }

    }

    /*-----------------------------------------------------------------------*/

    
    void Awake()
    {
       playerMove = (PlayerMove)FindObjectOfType(typeof(PlayerMove));

       if (GameObject.Find("BlackImageTransition") != null)
       {
            blackTransitionImage = GameObject.Find("BlackImageTransition").GetComponent<Image>();
       }

    }
    
    void Start()
    {
        
       if(!Application.isEditor)
       {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
       }
 
       var strSceneName = SceneManager.GetActiveScene().name;
  
       
       if(GetComponent<AudioSource>() != null)
       {
         audioSource = GetComponent<AudioSource>();
       }
       
        
        switch(interfaceGameScene)
        {
            case InterfaceGameScene.Game:
           
            _stateMenuScreen = MenuScreens.Empty;
            _loseScreen.SetActive(false);
            _pauseScreen.SetActive(false);
            _winScreen.SetActive(false);
            _gameOverScreen.SetActive(false);
            
            break; 
            
            case InterfaceGameScene.HeadQuarter:
            
            if(GameObject.Find("MenuSoundtrack") != null)
            {
                SceneManager.MoveGameObjectToScene(GameObject.Find("MenuSoundtrack"), SceneManager.GetActiveScene());
                Destroy(GameObject.Find("MenuSoundtrack"));
            }
      
           
            _stateMenuScreen = MenuScreens.Empty;
            _chooseStageScreen.SetActive(true);
            _loadingStageScreen.SetActive(false);
            
            break;

             case InterfaceGameScene.Menu:
            
  
            _stateMenuScreen = MenuScreens.MainMenu;
            _menuScreen.SetActive(true);
            _controlsScreen.SetActive(false);
            _optionsScreen.SetActive(false);
            
            break;
        }
        

    }

    public void ScreenFadeTransition()
    {
        
        
        if(_tempTime <= 1f)
        {
            _tempTime += Time.deltaTime;
            var alphaInterpolation = Mathf.Lerp(1f, 0, _tempTime);
            
            if(blackTransitionImage != null)
            {
                blackTransitionImage.color = new Color (0,0,0, alphaInterpolation);
            }
            
        }
        else
        {
            playerMove.freezeMove = false; 
            GameStateManager.Instance.State = GameStateManager.GameState.Run;
        }
    }

    public void WinInterface()
    {
       PlayerPrefs.SetInt("PlayerLifes", GameDataManager.Instance.tempLife);
       
       if(PlayerPrefs.GetInt("UnlockStages") < 12f)
       {
            SceneManager.LoadScene("WarRoom");
       }
       else
       {
            SceneManager.LoadScene("Credits");
       }
       
    }
 
    public void LoseInterface()
    {
         PlayerPrefs.SetInt("PlayerLifes", GameDataManager.Instance.tempLife);
         GameDataManager.Instance.DecreaseLifeCounter();
         SceneManager.LoadScene("Lose");
    }

    public void PauseInterface()
    {
         Time.timeScale=0;
        _pauseScreen.SetActive(true);
    }

    public void ContinueInterface()
    {
         Time.timeScale=1;
        _pauseScreen.SetActive(false);
    }

    public void ExitSceneInterface()
    {
         Time.timeScale=1;
    }



    public void DisablePauseInterface()
    {
        Time.timeScale=1;
        _pauseScreen.SetActive(false);

    }

    public void LoadingGameInterface()
    {
        _chooseStageScreen.SetActive(false);
        _loadingStageScreen.SetActive(true);
    }

    public void ControlsInterface()
    {
        //audioSource.PlayOneShot(audioClip);
        _stateMenuScreen = MenuScreens.Controls;
        _menuScreen.SetActive(false);
        _controlsScreen.SetActive(true);
    }

    public void MenuInterface()
    {
        _stateMenuScreen = MenuScreens.MainMenu;
        _menuScreen.SetActive(true);
        _controlsScreen.SetActive(false);
        _optionsScreen.SetActive(false);
        eventSystem.SetSelectedGameObject(GameObject.Find("StartBtn"));
    }

    public void OptionsInterface()
    {
        //audioSource.PlayOneShot(audioClip);
        _stateMenuScreen = MenuScreens.Options;
        _menuScreen.SetActive(false);
        _optionsScreen.SetActive(true);
        eventSystem.SetSelectedGameObject(GameObject.Find("EnglishBtn"));
    }

    public void IsCompleteGame()
    {
        PlayerPrefs.SetInt("TempCurrentStage", 0);
        PlayerPrefs.SetInt("UnlockStages", 0);
        PlayerPrefs.SetInt("PlayerLifes", 10);
        SceneManager.LoadScene("Menu");
    }

    public enum InterfaceGameScene
    {
       
        Menu = 0,
        HeadQuarter = 1,
        Game = 2
    }

    public enum MenuScreens
    {
        Empty = 0,
        MainMenu = 1,
        Options = 2,
        Controls = 3
    }
        
}
