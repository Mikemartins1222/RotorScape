using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStageBoundsManager : MonoBehaviour
{
    // standard camera bound top 22, bottom 7, left -430, right 176
    [Header("Passar aqui os triggers da limitador da câmera")]
    [SerializeField]
    CameraSideScrollerTrigger[] _cameraSideScrollerTrigger;

    [Header("Passar o limite de parede direito")]
    [SerializeField]
    GameObject _rightBound;

    [Header("Passar o boss aqui")]
    [SerializeField]
    GameObject _spawnBoss;

    bool _alreadySpawner;

    
    //Nunca deixar a base ao lado do limite direito do stage para não gerar bugs de câmera

    public void ChangeCameraBounds()
    {
        for(int i=0; i < _cameraSideScrollerTrigger.Length; i++)
        {
            
            _rightBound.SetActive(false);
            _cameraSideScrollerTrigger[i].positionCameraMaxRange[0] = 22f;
            _cameraSideScrollerTrigger[i].positionCameraMaxRange[1] = 7f;
            _cameraSideScrollerTrigger[i].positionCameraMaxRange[2] = -900f; //Não chumbar esses valores
            _cameraSideScrollerTrigger[i].positionCameraMaxRange[3] = 300f; 
        }
    }

    public void OnTriggerEnter(Collider other)
    {
        if(other.tag.Equals("Player"))
        {
            if(!_alreadySpawner)
            {
                GameOptionsManager.Instance.SetBossMusic();
                _rightBound.SetActive(true);
                _spawnBoss.SetActive(true);
                _alreadySpawner = true;


                for(int i=0; i < _cameraSideScrollerTrigger.Length; i++)
                {
            
                    _cameraSideScrollerTrigger[i].positionCameraMaxRange[0] = 22f;
                    _cameraSideScrollerTrigger[i].positionCameraMaxRange[1] = 7f;
                    _cameraSideScrollerTrigger[i].positionCameraMaxRange[2] = 270f; 
                   _cameraSideScrollerTrigger[i].positionCameraMaxRange[3] = 340f; 
                   //310 last value

                 }


            }
            
            Debug.Log("FECHAR LIMITE NOVAMENTE");
        }
    }
}
