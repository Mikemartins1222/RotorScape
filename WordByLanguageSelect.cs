using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

public class WordByLanguageSelect : MonoBehaviour
{
    [Header("Passar as strings referente aos idiomas")]
    [SerializeField]
    string[] languageSelector;

    Text text;

    void Awake()
    {
        if(GetComponent<Text>() != null)
        {
             text = GetComponent<Text>();
        }
       
    }
    void Start()
    {
        SwitchWordByLanguage();
    }

    //Criar o event para a troca de idioma

    public void SwitchWordByLanguage()
    {

        if(GameObject.Find("GameOptions").GetComponent<GameOptionsManager>() != null)
        {
             switch(GameOptionsManager.Instance._languageState)
             {
                case GameOptionsManager.LanguageGame.English:
                text.text = languageSelector[0]; 
                break;

                case GameOptionsManager.LanguageGame.Portuguese:
                text.text = languageSelector[1];
                break; 
             }
             
        }

    }

}
