using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameControllerManager : MonoBehaviour
{
        /*------------------------Singleton Design Pattern---------------------------*/

    private static GameControllerManager _Instance;
    public FixedJoystick fixedJoystick;
    public float inputPosZ, inputPosY;
    
    [Header("Verificar o device")]
    public bool isOnMobile, isOnDesktop, isStandardFire, isUsingItem, isSwitchItem, isChooseStage,
    isTurnLeft, isTurnRight, isPaused, isBackScreenMenu;

    PlayerMove _playerMove;

    GoToSceneByName _goToSceneByName;

    public AudioSource audioSource;
    
    [Header("Sons da UI para voltar")]
    public AudioClip audioClip;

    //[Header("Passar o gameObject da música do menu")]
    //[SerializeField]
    //GameObject _menuThemeGameObject;

    string tempLanguage;
    

    

    public static GameControllerManager Instance
    {
        get
        {
            _Instance = FindObjectOfType<GameControllerManager>();
            return _Instance;

        }

    }

    void Awake()
    {
       
       if(GetComponent<AudioSource>() != null)
       {
         audioSource = GetComponent<AudioSource>();
       }
      
       
       
       if(GameObject.Find("PlayerHelicopterPivot") != null)
       {
            _playerMove = GameObject.Find("PlayerHelicopterPivot").GetComponent<PlayerMove>();
       }

    }

    void Update()
    {
            GetControlDirectionalByDesktop();
            StandardFireInputByDesktop();
            UseItemByDesktop();
            SwitchItemByDesktop();
            PauseByDesktop();
            TurnLeftByKeyboard();
            TurnRightByKeyboard(); 
            ChooseStageByDesktop();
            BackMenus();
    }

    public void GetControlDirectionalByDesktop()
    {
        inputPosZ = Input.GetAxis("Horizontal"); 
        inputPosY = Input.GetAxis("Vertical");
    }

    
    public void PauseByDesktop()
    {
        if(Input.GetButtonDown("Submit"))
        {
            isPaused = true;
        }
    }

    public void BackMenus()
    {
        if(Input.GetButtonDown("Fire3"))
        {
           
           if(GameInterfaceManager.Instance != null)
           {
                
                if(GameInterfaceManager.Instance.interfaceGameScene == GameInterfaceManager.InterfaceGameScene.Menu)
                {

                   switch(GameInterfaceManager.Instance._stateMenuScreen)
                   {
                        
                        case GameInterfaceManager.MenuScreens.Controls:
                       
                        tempLanguage = GameOptionsManager.Instance.strLanguagueState;
                        GameOptionsManager.Instance.SetLanguage(tempLanguage);
                        SceneManager.LoadScene("Menu");
                        
                        break;
                        
                        case GameInterfaceManager.MenuScreens.Options:
                       
                        tempLanguage = GameOptionsManager.Instance.strLanguagueState;
                        GameOptionsManager.Instance.SetLanguage(tempLanguage);
                        SceneManager.LoadScene("Menu");

                        break;
 
                   }
                    
                }
                else if(GameInterfaceManager.Instance.interfaceGameScene == GameInterfaceManager.InterfaceGameScene.HeadQuarter)
                {
                            Debug.Log("VOLTAR PARA O MENU");
                            GetComponent<GoToSceneByName>().LoadingSceneByName(); 
                }     
           }
        }
    }
    

    public void StandardFireInputByDesktop()
    {
        if(Input.GetButtonDown("Fire1"))
        {
             if(GameStateManager.Instance != null)
             {
                if(GameStateManager.Instance.State == GameStateManager.GameState.Run)
                {
                    isStandardFire = true;
                }
             }
        }
    }

    public void ChooseStageByDesktop()
    {
        
        if(Input.GetButtonDown("Submit"))
        {  
            isChooseStage = true;
        }
    }
    

     public void UseItemByDesktop()
    {
        if(Input.GetButtonDown("Fire2"))
        {
           if(GameStateManager.Instance != null)
           {
                if(GameStateManager.Instance.State == GameStateManager.GameState.Run)
                {
                    isUsingItem = true; 
                }
           
           }
  
        }
        
    }


    public void SwitchItemByDesktop()
    {
        if(Input.GetButtonDown("Fire3"))
        {
           if(GameStateManager.Instance != null)
           {

                if(GameStateManager.Instance.State == GameStateManager.GameState.Run)
                {
                     isSwitchItem = true; 
                }
           } 
      
        }
    }


    public void TurnLeftByKeyboard()
    {
        if(Input.GetButtonDown("RotateLeft"))
        {   
            
            if(GameStateManager.Instance != null)
            { 
                if(GameStateManager.Instance.State == GameStateManager.GameState.Run)
                {
                     _playerMove.TurnLeft();
                }
            }
           
        }
    }

    public void TurnRightByKeyboard()
    {
       if(Input.GetButtonDown("RotateRight"))
        {   
            if(GameStateManager.Instance != null)
            { 
                if(GameStateManager.Instance.State == GameStateManager.GameState.Run)
                {
                     _playerMove.TurnRight();
                }
            }
        }
    }

}
