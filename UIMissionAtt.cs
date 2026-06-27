using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIMissionAtt : MonoBehaviour
{
    [Header("Mostrar atributos da missão 0 - Nome 1 - Reféns 2 - Alvos(Se tiver)")]
    [SerializeField]
    Text[] _text;
    SelectStageNav _selectStageNav;
    public string _scene;

    
    public MissionObject[] missionObject;

    void Awake()
    {
        Time.timeScale=1;
        //Debug.Log($"GAME TIME SCALE STATE {Time.timeScale}");
        _selectStageNav = GameObject.Find("PlayerNav").GetComponent<SelectStageNav>();
    }
  
    void Update()
    {
        _text[0].text = missionObject[_selectStageNav.index].scriptableNameMission; 
        _text[1].text = missionObject[_selectStageNav.index].scriptableBriefingMission.ToString();
        // Criar aqui mais um index para a descrição da missão em Português
        _scene = missionObject[_selectStageNav.index].name; 

        
        //Conseguir entrar na fase somente quando o helicóperto chegar em cima do marcador
        if(GameControllerManager.Instance.isChooseStage)
        {
            Debug.Log($"NÃO PODE IR PARA A FASE AINDA");
            
            if(_selectStageNav.canChooseStage)
            {

                Debug.Log($"TROCAR IR PARA A FASE{_scene}");
                StartCoroutine(ChooseStage(_scene));
                GameControllerManager.Instance.isChooseStage = false;
                GameInterfaceManager.Instance.LoadingGameInterface();
            }

            GameControllerManager.Instance.isChooseStage = false;

        }
        
    }

    public IEnumerator ChooseStage(string sceneName)
    {
        
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        while(!asyncLoad.isDone)
        {
            yield return null;
        }
    }
}
