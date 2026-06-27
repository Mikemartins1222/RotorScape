using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GameOptionsManager : MonoBehaviour
{
    private static GameOptionsManager _Instance;
    public LanguageGame _languageState;
    public StageMusic _stageMusicState; 

    //public AudioClip[] audioClips;

    public AudioSource[] _ostStageMusic; 
    public Text textOptionsSound;
    string strSoundState;
    public Text textOptionsLanguague;
    public string strLanguagueState;

    [SerializeField]
    [Header(("Está no menu Options"))]
    bool _isOptionsMenu;

    //AudioListener

    /*------------------------Singleton Design Pattern---------------------------*/
    public static GameOptionsManager Instance
    {
        get
        {
            _Instance = FindObjectOfType<GameOptionsManager>();
            return _Instance;

        }

    }
    /*-----------------------------------------------------------------------*/
    void Awake()
    {
        GetLanguage(); 
        GetOnOffGameMusic();

        if (_isOptionsMenu)
        {
            if(_languageState == LanguageGame.English)
            {
     
                    strLanguagueState = " English";

            }

            if(_languageState == LanguageGame.Portuguese)
            {
   
                    strLanguagueState = " Português";

            }

            if(textOptionsLanguague != null)
            {
                textOptionsLanguague.text = strLanguagueState;
            }
        }
    }

    public void SetLanguage(string language)
    {

        if(language == " English" || language == " Inglês")
        {
            PlayerPrefs.SetInt("Language", 0);
        }
        else if(language == " Portuguese" || language == " Português")
        {
            PlayerPrefs.SetInt("Language", 1);
        }

    } 

    
    
    
    public void SetMenuTextLanguage()
    {
        if(_languageState == LanguageGame.English)
        {
               if(strLanguagueState == " English")
               {
                    strLanguagueState = " Portuguese";

                    
               }
               else if(strLanguagueState == " Portuguese")
               {
                    strLanguagueState = " English";

                    
               }
        }
        else if(_languageState == LanguageGame.Portuguese)
        {
               if(strLanguagueState == " Inglês")
               {
                    strLanguagueState = " Português";

                    
               }
               else if(strLanguagueState == " Português")
               {
                    strLanguagueState = " Inglês";

                    
               }
        }

        if(textOptionsLanguague != null)
        {
            textOptionsLanguague.text = strLanguagueState;
            
        }
    }
    
    void GetLanguage() 
    {
   
        
        if(PlayerPrefs.GetInt("Language") == 0)
        {
            _languageState = LanguageGame.English;
        }
        else if(PlayerPrefs.GetInt("Language") == 1)
        {
            _languageState = LanguageGame.Portuguese;
        }

    }


    public void SetOnOffGameMusic()
    {
        if(PlayerPrefs.GetInt("GameMusic").Equals(0))
        {
            PlayerPrefs.SetInt("GameMusic", 1);
        }
        else if(PlayerPrefs.GetInt("GameMusic").Equals(1))
        {
            PlayerPrefs.SetInt("GameMusic", 0);
        }

        GetOnOffGameMusic();
        
    }


    public void GetOnOffGameMusic()
    {
        if(PlayerPrefs.GetInt("GameMusic") == 0)
        {
            _stageMusicState = StageMusic.On;

            if(textOptionsSound != null)
            {
                 if(PlayerPrefs.GetInt("Language") == 0)
                 {
                    strSoundState = " On";
                 }
                 else if(PlayerPrefs.GetInt("Language") == 1)
                 {
                    strSoundState = " Ligado";
                 }
                 
            }
           
            if(_ostStageMusic[0] != null)
            {
                _ostStageMusic[0].Play();
                
            }
            
        }
        else if(PlayerPrefs.GetInt("GameMusic") == 1)
        {
             _stageMusicState = StageMusic.Off;

            if(textOptionsSound != null)
            {
                 if(PlayerPrefs.GetInt("Language") == 0)
                 {
                    strSoundState = " Off";
                 }
                else if(PlayerPrefs.GetInt("Language") == 1)
                 {
                    strSoundState = " Desligado";
                 }
            }

            if(_ostStageMusic[0] != null)
            {
                _ostStageMusic[0].Stop();
            }
        }

        if(textOptionsSound != null)
        {
            textOptionsSound.text = strSoundState;
        }
    }

    public void SetBossMusic()
    {
        if(_ostStageMusic[0].isPlaying)
        {
            _ostStageMusic[0].Stop();
            _ostStageMusic[1].Play();
        }
        
    }
    

    public enum LanguageGame
    {
        English = 0,
        Portuguese = 1
        
    }

    public enum StageMusic
    {
        On = 0,
        Off = 1
    }
}
