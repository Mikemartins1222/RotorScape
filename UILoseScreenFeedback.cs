using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UILoseScreenFeedback : MonoBehaviour
{
    Text _text;
    
    [Header("Tempo para a troca de cena")]
    [SerializeField]
    float _time;

    string _scene;

    GameObject _spriteObject;
    //Passar aqui o sprite do objeto
    void Awake()
    {
        _text = GetComponent<Text>();
    }
    
    void Start()
    {
        if(PlayerPrefs.GetInt("PlayerLifes") <= 0)
        {
           
            
                if(GameOptionsManager.Instance._languageState == GameOptionsManager.LanguageGame.English)
                {
                     _text.text = "Game Over";
                }
                else if(GameOptionsManager.Instance._languageState == GameOptionsManager.LanguageGame.Portuguese)
                {
                      _text.text = "Fim de Jogo";
                }
            
            PlayerPrefs.SetInt("TempCurrentStage", 0);
            PlayerPrefs.SetInt("UnlockStages", 0);
            PlayerPrefs.SetInt("PlayerLifes", 10);
            _scene = "Menu";
            StartCoroutine(ChangeScene(_time, _scene));
            //Zerar todos os parametros do playerprefs do jogo
        }
        else
        {
            _text.text = $"X{PlayerPrefs.GetInt("PlayerLifes").ToString()}";
            _scene =  PlayerPrefs.GetString("CurrentStage");
            StartCoroutine(ChangeScene(_time, _scene));
        }
    }
    
    public IEnumerator ChangeScene(float time, string thisScene)
    {
        yield return new WaitForSeconds(time);
        SceneManager.LoadScene(thisScene);
    }
}
