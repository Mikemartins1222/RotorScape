using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRadio : MonoBehaviour
{
    AudioSource _audioSource;
    
    [Header("Som de rádio queda do helicóptero")]
    [SerializeField]
    AudioClip[] _helicopterDownAudioClip;

    [Header("Som de rádio de missão completa")]
    [SerializeField]
    AudioClip[] _helicopterCompleteMissionAudioClip;

    [Header("Som de rádio de todos os reféns salvos")]
    [SerializeField]
    AudioClip[] _helicopterAllHostagesRescuedAudioClip;
  
    [Header("Som de rádio de todos os alvos destruídos")]
    [SerializeField]
    AudioClip[] _helicopterAllTargetDestroyedsAudioClip;

    [Header("Som de rádio de muitos reféns mortos")]
    [SerializeField]
    AudioClip[] _helicopterManyHostagesDiedAudioClip;

    [Header("Tempo para duração da resposta")]
    [SerializeField]
    float _time;


    void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public void HelicopterDownRadioMessage()
    {
        //var indexAudioClip = Random.Range(0, 1);
        //_audioSource.PlayOneShot(_helicopterDownAudioClip[indexAudioClip]);
        //StartCoroutine(CentralAnswer(_helicopterDownAudioClip[2],_time));

    }

    public void HelicopterCompleteMissionRadioMessage()
    {
        //var indexAudioClip = Random.Range(0, 1);
        //_audioSource.PlayOneShot(_helicopterCompleteMissionAudioClip[indexAudioClip]);
        //StartCoroutine(CentralAnswer(_helicopterDownAudioClip[2],_time));
    }

    public void HelicopterAllHostagesRescuedRadioMessage()
    {
        //var indexAudioClip = Random.Range(0, 1);
        //_audioSource.PlayOneShot(_helicopterAllHostagesRescuedAudioClip[indexAudioClip]);
        //StartCoroutine(CentralAnswer(_helicopterDownAudioClip[2],_time));
    }

    public void HelicopterAllTargetsDestroyedRadioMessage()
    {
       // var indexAudioClip = Random.Range(0, 1);
       // _audioSource.PlayOneShot(_helicopterAllTargetDestroyedsAudioClip[indexAudioClip]);
        //StartCoroutine(CentralAnswer(_helicopterDownAudioClip[2],_time));
    }

    public void HelicopterManyHostagesDiedRadioMessage()
    {
       // var indexAudioClip = Random.Range(0, 1);
       // _audioSource.PlayOneShot(_helicopterManyHostagesDiedAudioClip[indexAudioClip]);
        //StartCoroutine(CentralAnswer(_helicopterDownAudioClip[2],_time));
    }

    public IEnumerator CentralAnswer(AudioClip audioclip, float time)
    {
       yield return new WaitForSecondsRealtime(time);
       _audioSource.PlayOneShot(audioclip);
       StopCoroutine(CentralAnswer(audioclip, time));

    }

    
}
