using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHostageList : MonoBehaviour
{
    [Header("Lista de Reféns")]
    public List<GameObject> hostagesList;

    public delegate void OnHostageInHelicopter(int hostageCount);
    public OnHostageInHelicopter onHostageInHelicopter;

    public delegate void OnMaxHostageHelicopter(int hostageCount);
    public OnMaxHostageHelicopter onMaxHostageHelicopter;

    GameObject _saveInHelicopter;

    [Header("Selecione a base correspondente a esse Trigger")]
    public BaseTrigger baseTrigger;
    
    [SerializeField]
    [Header("Tempo para spawnar cada refém")]
    float _timeToSpawnSavedHostages, _timeToSpawnFirstSavedHostages;

    [Header("Informa se o helicóptero já está cheio")]
    public bool fullHelicopter;

    const int MAXPASSENGERS = 10;

    AudioSource _audioSource;
    
    [SerializeField]
    [Header("0 - Som de refén no Heli")]
    AudioClip[] _audioClip;

    public float timeBetweenUnload;

    void Awake()
    {
        _saveInHelicopter = GameObject.Find("HostagesInHelicopter");
         _audioSource = GameObject.Find("HostagesInHelicopter").GetComponent<AudioSource>();
    }

    void Start()
    {
        onMaxHostageHelicopter += HelicopterIsFull;
    }
    
    public void HelicopterIsFull(int hostageCount)
    {
        if(hostageCount < MAXPASSENGERS)
        {
            fullHelicopter = false;
        }
        else
        {
            fullHelicopter = true;
            Debug.Log("O Helicóptero está cheio!!!");
        }
    }
    public void IncreaseHostage(GameObject hostage)
    {
       
        _audioSource.PlayOneShot(_audioClip[0]);
        hostage.transform.parent = _saveInHelicopter.transform;
        hostage.transform.position = _saveInHelicopter.transform.position; 
        hostagesList.Add(hostage);
        GameDataManager.Instance.minHostageSaves --;
        GameDataManager.Instance.DecreaseHostageCounter();

        
        if(onHostageInHelicopter != null)
        {
            onHostageInHelicopter?.Invoke(hostagesList.Count);
        }  
        
        if(onMaxHostageHelicopter != null)
        {
            onMaxHostageHelicopter?.Invoke(hostagesList.Count);
        }
    }

    public void DecreaseHostage(GameObject hostage)
    {
        hostagesList.Remove(hostage);

        if(onHostageInHelicopter != null)
        {
            onHostageInHelicopter?.Invoke(hostagesList.Count);
        }  

        if(onMaxHostageHelicopter != null)
        {
            onMaxHostageHelicopter?.Invoke(hostagesList.Count);
        }
    }


    public IEnumerator UnloadHostage()
    {
        
        while (baseTrigger.isUnloadHostages)
        {
           
            timeBetweenUnload += Time.deltaTime;
            
            if(timeBetweenUnload >= _timeToSpawnSavedHostages)
            {

                if(hostagesList.Count > 0)
                {
                    var hostage = hostagesList[0];
                    hostage.SetActive(true);
                    hostage.GetComponent<HostageAI>().state = HostageAI.HostageState.GoToBase;
                    DecreaseHostage(hostage);
                    hostage.transform.parent = null;
                }
                timeBetweenUnload = 0;
            }
      
            yield return null;
        }
        
    }

}
